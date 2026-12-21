using Library.Api;
using Library.Data;
using Library.Data.Storage;
using Library.Data.Users;
using Library.Lending;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var databasePath = builder.Configuration["UsersDatabase"] ?? "users.db";
var databaseConnection = new SqliteConnectionStringBuilder { DataSource = databasePath }.ToString();
builder.Services.AddDbContext<UserDbContext>(options => options.UseSqlite(databaseConnection));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUnitOfWork>(services => new UnitOfWork(services.GetRequiredService<UserDbContext>()));

var app = builder.Build();
await using (var scope = app.Services.CreateAsyncScope())
{
    var database = scope.ServiceProvider.GetRequiredService<UserDbContext>();
    await database.Database.EnsureCreatedAsync();
}

app.MapGet("/", () => Results.Ok(new { project = "Library Workshop", status = "ok" }));
app.MapGet("/sample-loan", () =>
{
    var lending = new LoanService(new InMemoryLoanStore());
    var loan = lending.Issue(1, 1, ReaderCategory.General, new DateOnly(2026, 12, 11));
    return Results.Ok(loan);
});

app.MapUsers();
app.Run();
