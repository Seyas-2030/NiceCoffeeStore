using NiceCoffee.Models.Entities;

namespace NiceCoffee.Services.Interfaces;

/// <summary>
/// Service for managing menu items and search/filtering.
/// </summary>
public interface IMenuService
{
    Task<IEnumerable<MenuItem>> GetAllAsync();
    Task<IEnumerable<MenuItem>> GetAvailableAsync();
    Task<IEnumerable<MenuItem>> SearchAsync(string? query, MenuCategory? category);
    Task<MenuItem?> GetByIdAsync(int id);
    Task<MenuItem> CreateAsync(MenuItem item);
    Task UpdateAsync(MenuItem item);
    Task DeleteAsync(int id);
}
