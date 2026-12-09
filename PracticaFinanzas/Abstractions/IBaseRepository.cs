using System.Linq.Expressions;

namespace SQLITEDemo.Abstractions
{
     public interface IBaseRepository<T> : IDisposable
          where T : TableData, new()
     {
          string? StatusMessage { get; set; }

          void SaveItem(T item);
          Task SaveItemAsync(T item);

          void SaveItemWithChildren(T item, bool recursive = false);
          Task SaveItemWithChildrenAsync(T item);

          T? GetItem(int id);
          T? GetItem(Expression<Func<T, bool>> predicate);

          List<T> GetItems();
          Task<List<T>> GetItemsAsync();

          List<T> GetItems(Expression<Func<T, bool>> predicate);

          List<T> GetItemsWithChildren();
          Task<List<T>> GetItemsWithChildrenAsync();

          void DeleteItem(T item);
          Task DeleteItemAsync(T item);
     }
}
