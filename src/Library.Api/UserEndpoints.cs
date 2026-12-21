using System.Text.RegularExpressions;
using Library.Data.Storage;
using Library.Data.Users;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Library.Api;

public sealed record UserInput(string? Login, string? PassHash);
public sealed record UserView(int Id, string Login);

public static partial class UserEndpoints
{
    public static void MapUsers(this WebApplication app)
    {
        var users = app.MapGroup("/user");
        users.MapPost("", CreateAsync);
        users.MapGet("/{id:int}", ReadAsync);
        users.MapPut("/{id:int}", UpdateAsync);
        users.MapDelete("/{id:int}", DeleteAsync);
    }

    private static async Task<IResult> CreateAsync(
        UserInput input, IUserRepository users, IUnitOfWork transaction, CancellationToken cancellation)
    {
        var login = NormalizeLogin(input.Login);
        if (login is null || input.PassHash is not string hash || !IsEncodedHash(hash))
            return InvalidInput();

        var user = new UserAccount { Login = login, PassHash = hash };
        await users.AddAsync(user, cancellation);
        if (!await SaveUniqueAsync(transaction, cancellation))
            return Duplicate();

        return Results.Created($"/user/{user.Id}", Project(user));
    }

    private static async Task<IResult> ReadAsync(int id, IUserRepository users, CancellationToken cancellation)
    {
        var user = await users.GetByIdAsync(id, cancellation);
        return user is null ? Missing() : Results.Ok(Project(user));
    }

    private static async Task<IResult> UpdateAsync(
        int id, UserInput input, IUserRepository users, IUnitOfWork transaction, CancellationToken cancellation)
    {
        var login = NormalizeLogin(input.Login);
        if (login is null || input.PassHash is not string hash || !IsEncodedHash(hash))
            return InvalidInput();

        var user = await users.GetByIdAsync(id, cancellation);
        if (user is null)
            return Missing();

        user.Login = login;
        user.PassHash = hash;
        return await SaveUniqueAsync(transaction, cancellation) ? Results.Ok(Project(user)) : Duplicate();
    }

    private static async Task<IResult> DeleteAsync(
        int id, IUserRepository users, IUnitOfWork transaction, CancellationToken cancellation)
    {
        if (await users.GetByIdAsync(id, cancellation) is null)
            return Missing();

        users.Delete(id);
        await transaction.SaveAsync(cancellation);
        return Results.Ok(new { id, deleted = true });
    }

    private static async Task<bool> SaveUniqueAsync(IUnitOfWork transaction, CancellationToken cancellation)
    {
        try
        {
            await transaction.SaveAsync(cancellation);
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            return false;
        }
    }

    private static string? NormalizeLogin(string? value)
    {
        var login = value?.Trim().ToLowerInvariant();
        return login is not null && LoginPattern().IsMatch(login) ? login : null;
    }

    // The training API accepts a precomputed, salted PBKDF2 hash and never returns it.
    private static bool IsEncodedHash(string value)
    {
        if (value.Length > 160)
            return false;

        var parts = value.Split('$');
        if (parts.Length != 4 || parts[0] != "pbkdf2-sha256" || parts[1] != "600000")
            return false;

        Span<byte> decoded = stackalloc byte[32];
        return Convert.TryFromBase64String(parts[2], decoded, out int saltLength) && saltLength == 16
            && Convert.TryFromBase64String(parts[3], decoded, out int hashLength) && hashLength == 32;
    }

    private static UserView Project(UserAccount user) => new(user.Id, user.Login);
    private static IResult Missing() => Results.NotFound(new { error = "User not found" });
    private static IResult Duplicate() => Results.Conflict(new { error = "Login already exists" });
    private static IResult InvalidInput() => Results.BadRequest(new
    {
        error = "Use a 3–32 character login and a salted pbkdf2-sha256 hash."
    });

    [GeneratedRegex(@"\A[a-z0-9_.-]{3,32}\z", RegexOptions.CultureInvariant)]
    private static partial Regex LoginPattern();
}
