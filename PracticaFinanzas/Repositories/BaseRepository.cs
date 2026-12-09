using Microsoft.EntityFrameworkCore;
using PracticaFinanzas.Data;
using SQLITEDemo.Abstractions;
using System.Linq.Expressions;

namespace SQLITEDemo.Repositories
{
     public class BaseRepository<T> : IBaseRepository<T>
          where T : TableData, new()
     {
          protected readonly IDbContextFactory<AppDbContext> _contextFactory;
          public string? StatusMessage { get; set; }

          public BaseRepository(IDbContextFactory<AppDbContext> contextFactory)
          {
               _contextFactory = contextFactory;

               using var context = _contextFactory.CreateDbContext();
               context.InitializeDatabase();
          }

          public void DeleteItem(T item)
          {
               if (item == null || item.Id == 0)
               {
                    StatusMessage = "No valid item selected to delete.";
                    return;
               }

               try
               {
                    using var context = _contextFactory.CreateDbContext();
                    var existing = context.Set<T>().Find(item.Id);
                    if (existing != null)
                    {
                         context.Set<T>().Remove(existing);
                         int result = context.SaveChanges();
                         StatusMessage = $"{result} row(s) deleted";
                    }
               }
               catch (Exception ex)
               {
                    StatusMessage = $"Error: {ex.Message}";
               }
          }

          public async Task DeleteItemAsync(T item)
          {
               if (item == null || item.Id == 0)
               {
                    StatusMessage = "No valid item selected to delete.";
                    return;
               }

               try
               {
                    await using var context = await _contextFactory.CreateDbContextAsync();
                    var existing = await context.Set<T>().FindAsync(item.Id);
                    if (existing != null)
                    {
                         context.Set<T>().Remove(existing);
                         int result = await context.SaveChangesAsync();
                         StatusMessage = $"{result} row(s) deleted";
                    }
               }
               catch (Exception ex)
               {
                    StatusMessage = $"Error: {ex.Message}";
               }
          }

          public T? GetItem(int id)
          {
               try
               {
                    using var context = _contextFactory.CreateDbContext();
                    return context.Set<T>()
                         .AsNoTracking()
                         .FirstOrDefault(x => x.Id == id);
               }
               catch (Exception ex)
               {
                    StatusMessage = $"Error: {ex.Message}";
               }
               return null;
          }

          public T? GetItem(Expression<Func<T, bool>> predicate)
          {
               try
               {
                    using var context = _contextFactory.CreateDbContext();
                    return context.Set<T>()
                         .AsNoTracking()
                         .Where(predicate)
                         .FirstOrDefault();
               }
               catch (Exception ex)
               {
                    StatusMessage = $"Error: {ex.Message}";
               }
               return null;
          }

          public List<T> GetItems()
          {
               try
               {
                    using var context = _contextFactory.CreateDbContext();
                    return context.Set<T>()
                         .AsNoTracking()
                         .ToList();
               }
               catch (Exception ex)
               {
                    StatusMessage = $"Error: {ex.Message}";
               }
               return new List<T>();
          }

          public async Task<List<T>> GetItemsAsync()
          {
               try
               {
                    await using var context = await _contextFactory.CreateDbContextAsync();
                    return await context.Set<T>()
                         .AsNoTracking()
                         .ToListAsync();
               }
               catch (Exception ex)
               {
                    StatusMessage = $"Error: {ex.Message}";
               }
               return new List<T>();
          }

          public List<T> GetItems(Expression<Func<T, bool>> predicate)
          {
               try
               {
                    using var context = _contextFactory.CreateDbContext();
                    return context.Set<T>()
                         .AsNoTracking()
                         .Where(predicate)
                         .ToList();
               }
               catch (Exception ex)
               {
                    StatusMessage = $"Error: {ex.Message}";
               }
               return new List<T>();
          }

          public void SaveItem(T item)
          {
               if (item == null) return;

               try
               {
                    using var context = _contextFactory.CreateDbContext();
                    if (item.Id != 0)
                    {
                         context.Entry(item).State = EntityState.Modified;
                         int result = context.SaveChanges();
                         StatusMessage = $"{result} row(s) updated";
                    }
                    else
                    {
                         context.Set<T>().Add(item);
                         int result = context.SaveChanges();
                         StatusMessage = $"{result} row(s) added";
                    }
               }
               catch (Exception ex)
               {
                    StatusMessage = $"Error: {ex.Message}";
               }
          }

          public async Task SaveItemAsync(T item)
          {
               if (item == null) return;

               try
               {
                    await using var context = await _contextFactory.CreateDbContextAsync();
                    if (item.Id != 0)
                    {
                         context.Entry(item).State = EntityState.Modified;
                         int result = await context.SaveChangesAsync();
                         StatusMessage = $"{result} row(s) updated";
                    }
                    else
                    {
                         await context.Set<T>().AddAsync(item);
                         int result = await context.SaveChangesAsync();
                         StatusMessage = $"{result} row(s) added";
                    }
               }
               catch (Exception ex)
               {
                    StatusMessage = $"Error: {ex.Message}";
               }
          }

          public void SaveItemWithChildren(T item, bool recursive = false)
          {
               if (item == null) return;

               try
               {
                    using var context = _contextFactory.CreateDbContext();
                    if (item.Id != 0)
                    {
                         context.Set<T>().Update(item);
                         int result = context.SaveChanges();
                         StatusMessage = $"{result} row(s) updated with children";
                    }
                    else
                    {
                         context.Set<T>().Add(item);
                         int result = context.SaveChanges();
                         StatusMessage = $"{result} row(s) added with children";
                    }
               }
               catch (Exception ex)
               {
                    StatusMessage = $"Error: {ex.Message}";
               }
          }

          public async Task SaveItemWithChildrenAsync(T item)
          {
               if (item == null) return;

               try
               {
                    await using var context = await _contextFactory.CreateDbContextAsync();
                    if (item.Id != 0)
                    {
                         context.Set<T>().Update(item);
                         int result = await context.SaveChangesAsync();
                         StatusMessage = $"{result} row(s) updated with children";
                    }
                    else
                    {
                         await context.Set<T>().AddAsync(item);
                         int result = await context.SaveChangesAsync();
                         StatusMessage = $"{result} row(s) added with children";
                    }
               }
               catch (Exception ex)
               {
                    StatusMessage = $"Error: {ex.Message}";
               }
          }

          public List<T> GetItemsWithChildren()
          {
               try
               {
                    using var context = _contextFactory.CreateDbContext();
                    IQueryable<T> query = context.Set<T>().AsNoTracking();

                    var navigations = context.Model.FindEntityType(typeof(T))?.GetNavigations();
                    if (navigations != null)
                    {
                         foreach (var navigation in navigations)
                         {
                              query = query.Include(navigation.Name);
                         }
                    }

                    return query.ToList();
               }
               catch (Exception ex)
               {
                    StatusMessage = $"Error: {ex.Message}";
               }
               return new List<T>();
          }

          public async Task<List<T>> GetItemsWithChildrenAsync()
          {
               try
               {
                    await using var context = await _contextFactory.CreateDbContextAsync();
                    IQueryable<T> query = context.Set<T>().AsNoTracking();

                    var navigations = context.Model.FindEntityType(typeof(T))?.GetNavigations();
                    if (navigations != null)
                    {
                         foreach (var navigation in navigations)
                         {
                              query = query.Include(navigation.Name);
                         }
                    }

                    return await query.ToListAsync();
               }
               catch (Exception ex)
               {
                    StatusMessage = $"Error: {ex.Message}";
               }
               return new List<T>();
          }

          public void Dispose()
          {
               // Cada operación crea y libera su propio DbContext de forma segura mediante IDbContextFactory.
               GC.SuppressFinalize(this);
          }
     }
}
