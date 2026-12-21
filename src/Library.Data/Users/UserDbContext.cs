using Library.Data.Storage;
using Microsoft.EntityFrameworkCore;

namespace Library.Data.Users;

public sealed class UserAccount
{
    public int Id { get; set; }
    public required string Login { get; set; }
    public required string PassHash { get; set; }
}

public sealed class UserDbContext(DbContextOptions<UserDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder model)
    {
        var user = model.Entity<UserAccount>();
        user.ToTable("User");
        user.Property(account => account.Login).HasMaxLength(32).IsRequired();
        user.Property(account => account.PassHash).HasMaxLength(160).IsRequired();
        user.HasIndex(account => account.Login).IsUnique();
    }
}

public interface IUserRepository : IRepository<UserAccount>;

public sealed class UserRepository(UserDbContext context) : EfRepository<UserAccount>(context), IUserRepository;
