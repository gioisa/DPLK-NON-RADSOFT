using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using System.Data.Common;

namespace Radsoft.DPLK.Front.Data.UnitOfWork;

#region Change Log
public enum ChangeLogType
{
    ADD,
    EDIT,
    DELETE
}

public class ChangeLog
{
    public required string Entity { get; set; }
    public required string PrimaryKey { get; set; }
    public ChangeLogType Type { get; set; }
    public List<ChangeLogProperties> Property { get; set; } = [];
    public DateTime DateChanged { get; set; }
}

public class ChangeLogProperties
{
    public required string Property { get; set; }
    public string OldValue { get; set; }
    public required string NewValue { get; set; }
}
#endregion

public interface IEntity { }

public interface IUnitOfWork<TDbContext> : IDisposable where TDbContext : DbContext
{
    IQueryable<TEntity> Entity<TEntity>() where TEntity : class, IEntity;

    void Add<TEntity>(TEntity entity) where TEntity : class, IEntity;

    void Add<TEntity>(IEnumerable<TEntity> items) where TEntity : class, IEntity;

    Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> AddSave<TEntity>(TEntity entity) where TEntity : class, IEntity;

    Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> AddSave<TEntity>(IEnumerable<TEntity> items) where TEntity : class, IEntity;

    void Update<TEntity>(TEntity entity) where TEntity : class, IEntity;

    void Update<TEntity>(IEnumerable<TEntity> items) where TEntity : class, IEntity;

    Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> UpdateSave<TEntity>(TEntity entity) where TEntity : class, IEntity;

    Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> UpdateSave<TEntity>(IEnumerable<TEntity> items) where TEntity : class, IEntity;

    void Delete<TEntity>(TEntity entity) where TEntity : class, IEntity;

    void Delete<TEntity>(IEnumerable<TEntity> items) where TEntity : class, IEntity;

    Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> DeleteSave<TEntity>(TEntity entity) where TEntity : class, IEntity;

    Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> DeleteSave<TEntity>(IEnumerable<TEntity> items) where TEntity : class, IEntity;

    Task<List<TEntity>> List<TEntity>(IQueryable<TEntity> query) where TEntity : IEntity;

    Task<TEntity> Single<TEntity>(IQueryable<TEntity> query) where TEntity : IEntity;

    Task<int> Count<TEntity>(IQueryable<TEntity> query) where TEntity : IEntity;

    Task<bool> Any<TEntity>(IQueryable<TEntity> query) where TEntity : IEntity;

    void ExecuteQuery(string query);

    Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> ExecuteQuerySave(string query);

    Task<(bool Success, string Message, T Result, Exception ex)> SingleQuery<T>(string query) where T : class;

    Task<(bool Success, string Message, List<T> Result, Exception ex)> ListQuery<T>(string query) where T : class;

    Task<(bool Success, string Message, List<Dictionary<string, string>> Result, Exception ex)> DynamicQuery(string query);

    Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> Commit();

    Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> Commit<T>(Func<T> f);
    void Attach<TEntity>(TEntity entity) where TEntity : class, IEntity;

    void Attach<TEntity>(IEnumerable<TEntity> items) where TEntity : class, IEntity;
}

public class UnitOfWork<TDbContext> : IUnitOfWork<TDbContext>, IDisposable where TDbContext : DbContext
{
    private readonly TDbContext _Context;

    public UnitOfWork(TDbContext context)
    {
        _Context = context;
    }

    public IQueryable<TEntity> Entity<TEntity>() where TEntity : class, IEntity
    {
        return _Context.Set<TEntity>();
    }

    public async Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> Commit()
    {
        try
        {
            return await SaveChanges();
        }
        catch (Exception ex2)
        {
            Exception ex = ex2;
            return (false, ex.Message, ex, null);
        }
    }

    public async Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> Commit<T>(Func<T> f)
    {
        using IDbContextTransaction transaction = await _Context.Database.BeginTransactionAsync();
        try
        {
            f();
            (bool Success, string Message, Exception ex, List<ChangeLog> log) save = await SaveChanges();
            await transaction.CommitAsync();
            return (true, "success", null, save.log);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return (false, ex.Message, ex, null);
        }
    }

    public void Dispose()
    {
        Thread.Sleep(1000);
        _Context.Dispose();
    }

    public void Add<TEntity>(TEntity entity) where TEntity : class, IEntity
    {
        _Context.Set<TEntity>().Add(entity);
    }

    public void Add<TEntity>(IEnumerable<TEntity> items) where TEntity : class, IEntity
    {
        _Context.Set<TEntity>().AddRange(items);
    }

    public async Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> AddSave<TEntity>(TEntity entity) where TEntity : class, IEntity
    {
        try
        {
            _Context.Set<TEntity>().Add(entity);
            return await SaveChanges();
        }
        catch (Exception ex2)
        {
            Exception ex = ex2;
            return (false, ex.Message, ex, null);
        }
    }

    public async Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> AddSave<TEntity>(IEnumerable<TEntity> items) where TEntity : class, IEntity
    {
        try
        {
            _Context.Set<TEntity>().AddRange(items);
            return await SaveChanges();
        }
        catch (Exception ex2)
        {
            Exception ex = ex2;
            return (false, ex.Message, ex, null);
        }
    }

    public void Update<TEntity>(TEntity entity) where TEntity : class, IEntity
    {
        _Context.Set<TEntity>().Update(entity);
    }

    public void Update<TEntity>(IEnumerable<TEntity> items) where TEntity : class, IEntity
    {
        _Context.Set<TEntity>().UpdateRange(items);
    }

    public async Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> UpdateSave<TEntity>(TEntity entity) where TEntity : class, IEntity
    {
        try
        {
            _Context.Set<TEntity>().Update(entity);
            return await SaveChanges();
        }
        catch (Exception ex2)
        {
            Exception ex = ex2;
            return (false, ex.Message, ex, null);
        }
    }

    public async Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> UpdateSave<TEntity>(IEnumerable<TEntity> items) where TEntity : class, IEntity
    {
        try
        {
            _Context.Set<TEntity>().UpdateRange(items);
            await _Context.SaveChangesAsync();
            return await SaveChanges();
        }
        catch (Exception ex2)
        {
            Exception ex = ex2;
            return (false, ex.Message, ex, null);
        }
    }

    public void Delete<TEntity>(TEntity entity) where TEntity : class, IEntity
    {
        _Context.Set<TEntity>().Remove(entity);
    }

    public void Delete<TEntity>(IEnumerable<TEntity> items) where TEntity : class, IEntity
    {
        _Context.Set<TEntity>().RemoveRange(items);
    }

    public async Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> DeleteSave<TEntity>(TEntity entity) where TEntity : class, IEntity
    {
        try
        {
            _Context.Set<TEntity>().Remove(entity);
            return await SaveChanges();
        }
        catch (Exception ex2)
        {
            Exception ex = ex2;
            return (false, ex.Message, ex, null);
        }
    }

    public async Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> DeleteSave<TEntity>(IEnumerable<TEntity> items) where TEntity : class, IEntity
    {
        try
        {
            _Context.Set<TEntity>().RemoveRange(items);
            return await SaveChanges();
        }
        catch (Exception ex2)
        {
            Exception ex = ex2;
            return (false, ex.Message, ex, null);
        }
    }

    public void ExecuteQuery(string query)
    {
        _Context.Database.ExecuteSqlRaw(query);
    }

    public async Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> ExecuteQuerySave(string query)
    {
        try
        {
            _Context.Database.ExecuteSqlRaw(query);
            return await SaveChanges();
        }
        catch (Exception ex2)
        {
            Exception ex = ex2;
            return (false, ex.Message, ex, null);
        }
    }

    public async Task<List<TEntity>> List<TEntity>(IQueryable<TEntity> query) where TEntity : IEntity
    {
        return await EntityFrameworkQueryableExtensions.ToListAsync(query);
    }

    public async Task<TEntity> Single<TEntity>(IQueryable<TEntity> query) where TEntity : IEntity
    {
        return await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync(query);
    }

    public async Task<int> Count<TEntity>(IQueryable<TEntity> query) where TEntity : IEntity
    {
        return await EntityFrameworkQueryableExtensions.CountAsync(query);
    }

    public async Task<bool> Any<TEntity>(IQueryable<TEntity> query) where TEntity : IEntity
    {
        return await EntityFrameworkQueryableExtensions.AnyAsync(query);
    }

    public async Task<(bool Success, string Message, List<T> Result, Exception ex)> ListQuery<T>(string query) where T : class
    {
        try
        {
            return (true, "success", await EntityFrameworkQueryableExtensions.ToListAsync(_Context.Database.SqlQueryRaw<T>(query, Array.Empty<object>())), null);
        }
        catch (Exception ex2)
        {
            Exception ex = ex2;
            return (false, ex.Message, null, ex);
        }
    }

    public async Task<(bool Success, string Message, T Result, Exception ex)> SingleQuery<T>(string query) where T : class
    {
        try
        {
            return (true, "success", await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync(_Context.Database.SqlQueryRaw<T>(query, Array.Empty<object>())), null);
        }
        catch (Exception ex2)
        {
            Exception ex = ex2;
            return (false, ex.Message, null, ex);
        }
    }

    public async Task<(bool Success, string Message, List<Dictionary<string, string>> Result, Exception ex)> DynamicQuery(string query)
    {
        try
        {
            List<Dictionary<string, string>> listDictionary = new List<Dictionary<string, string>>();
            using (DbCommand command = _Context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = query;
                command.CommandType = CommandType.Text;
                await _Context.Database.OpenConnectionAsync();
                using (DbDataReader reader = await command.ExecuteReaderAsync())
                {
                    List<string> columns2 = Enumerable.Range(0, reader.FieldCount).Select(reader.GetName).ToList();
                    columns2 = columns2.Distinct().ToList();
                    while (reader.Read())
                    {
                        Dictionary<string, string> dictionary = new Dictionary<string, string>();
                        foreach (string column in columns2)
                        {
                            dictionary.Add(column, reader[column].ToString());
                        }

                        listDictionary.Add(dictionary);
                    }
                }

                await _Context.Database.CloseConnectionAsync();
            }

            return (true, "Success", listDictionary, null);
        }
        catch (Exception ex2)
        {
            Exception ex = ex2;
            return (false, ex.Message, null, ex);
        }
    }

    private async Task<(bool Success, string Message, Exception ex, List<ChangeLog> log)> SaveChanges()
    {
        try
        {
            List<EntityEntry> modified = (
                from p in _Context.ChangeTracker.Entries()
                where p.State == EntityState.Modified
                select p
            ).ToList();

            List<EntityEntry> add = (
                from p in _Context.ChangeTracker.Entries()
                where p.State == EntityState.Added
                select p
            ).ToList();

            List<EntityEntry> delete = (
                from p in _Context.ChangeTracker.Entries()
                where p.State == EntityState.Deleted
                select p
            ).ToList();

            List<ChangeLog> dataBefore = [];

            foreach (EntityEntry entry in modified)
            {
                var entity = await _Context.Entry(entry.Entity).GetDatabaseValuesAsync();

                dataBefore.Add(new ChangeLog
                {
                    Entity = entry.Entity.GetType().Name,
                    PrimaryKey = GetPrimaryKeyValue(entry),
                    Property = entry.Properties
                        .Select(a => new ChangeLogProperties
                        {
                            Property = a.Metadata.Name,
                            OldValue = entity[a.Metadata.Name]?.ToString() ?? "-",
                            NewValue = "-"
                        }).ToList()
                });
            }

            await _Context.SaveChangesAsync();

            List<ChangeLog> changelog = [];

            foreach (EntityEntry entry in modified)
            {
                string entityName = entry.Entity.GetType().Name;
                string primaryKey = GetPrimaryKeyValue(entry);

                var dataBeforeProps = dataBefore
                    .Where(a => a.Entity == entityName && a.PrimaryKey == primaryKey)
                    .Select(a => a.Property)
                    .FirstOrDefault();

                List<ChangeLogProperties> properties = [];

                foreach (var item in entry.Properties)
                {
                    var property = item.Metadata.Name;
                    var newValue = item.CurrentValue?.ToString() ?? "-";
                    var dataBeforePropObj = dataBeforeProps
                        .Where(a => a.Property == property)
                        .FirstOrDefault();

                    if (dataBeforePropObj != null && dataBeforePropObj.OldValue != newValue)
                    {
                        properties.Add(new ChangeLogProperties
                        {
                            Property = property,
                            OldValue = dataBeforePropObj.OldValue,
                            NewValue = newValue
                        });
                    }
                }

                changelog.Add(new ChangeLog
                {
                    Entity = entityName,
                    PrimaryKey = primaryKey,
                    Type = ChangeLogType.EDIT,
                    Property = properties,
                    DateChanged = DateTime.UtcNow
                });
            }

            foreach (EntityEntry entry in delete)
            {
                changelog.Add(new ChangeLog
                {
                    Entity = entry.Entity.GetType().Name,
                    PrimaryKey = GetPrimaryKeyValue(entry),
                    Type = ChangeLogType.DELETE,
                    DateChanged = DateTime.UtcNow
                });
            }

            foreach (EntityEntry entry in add)
            {
                changelog.Add(new ChangeLog
                {
                    Entity = entry.Entity.GetType().Name,
                    PrimaryKey = GetPrimaryKeyValue(entry),
                    Type = ChangeLogType.ADD,
                    Property = entry.Properties
                        .Select(a => new ChangeLogProperties
                        {
                            Property = a.Metadata.Name,
                            OldValue = null,
                            NewValue = a.CurrentValue?.ToString() ?? "-"
                        })
                        .ToList(),
                    DateChanged = DateTime.UtcNow
                });
            }

            return (true, "success", null, changelog);
        }
        catch (Exception ex2)
        {
            Exception ex = ex2;
            return (false, ex.Message, ex, null);
        }
    }

    public void Attach<TEntity>(TEntity entity) where TEntity : class, IEntity
    {
        _Context.Set<TEntity>().Attach(entity);
    }

    public void Attach<TEntity>(IEnumerable<TEntity> items) where TEntity : class, IEntity
    {
        _Context.Set<TEntity>().AttachRange(items);
    }

    private static string GetPrimaryKeyValue(EntityEntry entity)
    {
        EntityEntry entity2 = entity;
        string text = entity2.Metadata.FindPrimaryKey()?.Properties.Select((IProperty p) => entity2.Property(p.Name).CurrentValue)?.FirstOrDefault()?.ToString();
        return text ?? "-";
    }
}
