using RestApiDemo.Models;

namespace RestApiDemo.Services;

public interface IItemService
{
    Task<IEnumerable<Item>> GetAllAsync();
    Task<Item?> GetByIdAsync(int id);
    Task<Item> CreateAsync(string name, string description);
    Task<Item?> UpdateAsync(int id, string name, string description);
    Task<bool> DeleteAsync(int id);
}
