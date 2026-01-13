using RestApiDemo.Models;

namespace RestApiDemo.Services;

public class ItemService : IItemService
{
    private readonly List<Item> _items;
    private int _nextId;
    private readonly object _lock = new();

    public ItemService()
    {
        _items = new List<Item>
        {
            new() { Id = 1, Name = "Item One", Description = "First item description" },
            new() { Id = 2, Name = "Item Two", Description = "Second item description" },
            new() { Id = 3, Name = "Item Three", Description = "Third item description" }
        };
        _nextId = 4;
    }

    public Task<IEnumerable<Item>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult<IEnumerable<Item>>(_items.ToList());
        }
    }

    public Task<Item?> GetByIdAsync(int id)
    {
        lock (_lock)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            return Task.FromResult(item);
        }
    }

    public Task<Item> CreateAsync(string name, string description)
    {
        lock (_lock)
        {
            var item = new Item
            {
                Id = _nextId++,
                Name = name,
                Description = description,
                CreatedAt = DateTime.UtcNow
            };
            _items.Add(item);
            return Task.FromResult(item);
        }
    }

    public Task<Item?> UpdateAsync(int id, string name, string description)
    {
        lock (_lock)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            if (item is null)
                return Task.FromResult<Item?>(null);

            item.Name = name;
            item.Description = description;
            item.UpdatedAt = DateTime.UtcNow;

            return Task.FromResult<Item?>(item);
        }
    }

    public Task<bool> DeleteAsync(int id)
    {
        lock (_lock)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            if (item is null)
                return Task.FromResult(false);

            _items.Remove(item);
            return Task.FromResult(true);
        }
    }
}
