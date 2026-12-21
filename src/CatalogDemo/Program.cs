using Library.Data.Catalog;
using Library.Data.Storage;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

using var connection = new SqliteConnection("Data Source=:memory:");
await connection.OpenAsync();

var options = new DbContextOptionsBuilder<CatalogDbContext>().UseSqlite(connection).Options;
await using var context = new CatalogDbContext(options);
await context.Database.EnsureCreatedAsync();

IBookRepository books = new BookRepository(context);
IRepository<Author> authors = new EfRepository<Author>(context);
IUnitOfWork transaction = new UnitOfWork(context);

var author = new Author { FullName = "Урсула Ле Гуин" };
var book = new Book { Title = "Волшебник Земноморья", Isbn = "9780441478125" };
book.AuthorLinks.Add(new BookAuthor { Author = author, Book = book });
await authors.AddAsync(author);
await books.AddAsync(book);
var written = await transaction.SaveAsync();
Console.WriteLine($"CREATE: id={book.Id}; записей в транзакции={written}");

context.ChangeTracker.Clear();
var loaded = await books.GetByIdAsync(book.Id)
    ?? throw new InvalidOperationException("Книга отсутствует после сохранения.");
Console.WriteLine($"READ: {loaded.Title}; ISBN={loaded.Isbn}");
var matches = await books.FindByAuthorAsync(author.FullName);
Console.WriteLine($"Поиск по автору: {matches.Count}; GET ALL: {books.GetAll().Count()}");

loaded.Title += " · новое издание";
books.Update(loaded);
await transaction.SaveAsync();
context.ChangeTracker.Clear();
Console.WriteLine($"UPDATE: {books.GetById(book.Id)?.Title}");

books.Delete(book.Id);
transaction.Save();
context.ChangeTracker.Clear();
Console.WriteLine($"DELETE: осталось книг {books.GetAll().Count()}");
