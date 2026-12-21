using Library.Data.Storage;
using Microsoft.EntityFrameworkCore;

namespace Library.Data.Catalog;

public interface IBookRepository : IRepository<Book>
{
    Task<List<Book>> FindByAuthorAsync(string fullName, CancellationToken cancellationToken = default);
}

public sealed class BookRepository(CatalogDbContext context) : EfRepository<Book>(context), IBookRepository
{
    public Task<List<Book>> FindByAuthorAsync(string fullName, CancellationToken cancellationToken = default) =>
        Entities.AsNoTracking()
            .Where(book => book.AuthorLinks.Any(link => link.Author.FullName == fullName))
            .OrderBy(book => book.Title).ThenBy(book => book.Id)
            .ToListAsync(cancellationToken);
}
