using Microsoft.EntityFrameworkCore;

namespace Library.Data.Catalog;

public sealed class Book
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Isbn { get; set; }
    public List<BookAuthor> AuthorLinks { get; } = [];
}

public sealed class Author
{
    public int Id { get; set; }
    public required string FullName { get; set; }
    public List<BookAuthor> BookLinks { get; } = [];
}

public sealed class BookAuthor
{
    public int BookId { get; set; }
    public required Book Book { get; set; }
    public int AuthorId { get; set; }
    public required Author Author { get; set; }
}

public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Book>().ToTable("Book").HasIndex(book => book.Isbn).IsUnique();
        model.Entity<Author>().ToTable("Author");
        model.Entity<BookAuthor>().ToTable("BookAuthor").HasKey(link => new { link.BookId, link.AuthorId });
        model.Entity<BookAuthor>().HasOne(link => link.Book).WithMany(book => book.AuthorLinks);
        model.Entity<BookAuthor>().HasOne(link => link.Author).WithMany(author => author.BookLinks);
    }
}
