using Microsoft.EntityFrameworkCore;

namespace Library.Data.Storage;

public interface IRepository<T> where T : class
{
    T? GetById(int id);
    IEnumerable<T> GetAll();
    void Add(T entity);
    void Update(T entity);
    void Delete(int id);

    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
}

// Repository operations change the context; the unit of work commits them together.
public class EfRepository<T>(DbContext context) : IRepository<T> where T : class
{
    protected DbSet<T> Entities => context.Set<T>();

    public T? GetById(int id) => Entities.Find(id);
    public IEnumerable<T> GetAll() => Entities.AsNoTracking().ToList();
    public void Add(T entity) => Entities.Add(entity);
    public void Update(T entity) => Entities.Update(entity);

    public void Delete(int id)
    {
        var entity = GetById(id) ?? throw new KeyNotFoundException($"Unknown {typeof(T).Name} id {id}.");
        Entities.Remove(entity);
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await Entities.FindAsync([id], cancellationToken);

    public Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Entities.AsNoTracking().ToListAsync(cancellationToken);

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default) =>
        await Entities.AddAsync(entity, cancellationToken);
}

public interface IUnitOfWork
{
    int Save();
    Task<int> SaveAsync(CancellationToken cancellationToken = default);
}

public sealed class UnitOfWork(DbContext context) : IUnitOfWork
{
    public int Save() => context.SaveChanges();
    public Task<int> SaveAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
