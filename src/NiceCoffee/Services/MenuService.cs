using Microsoft.EntityFrameworkCore;
using NiceCoffee.Data;
using NiceCoffee.Models.Entities;
using NiceCoffee.Services.Interfaces;

namespace NiceCoffee.Services;

/// <summary>
/// Implementation of <see cref="IMenuService"/> using EF Core.
/// </summary>
public class MenuService : IMenuService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<MenuService> _logger;

    public MenuService(ApplicationDbContext context, ILogger<MenuService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<MenuItem>> GetAllAsync()
    {
        return await _context.MenuItems
            .AsNoTracking()
            .OrderBy(m => m.Category)
            .ThenBy(m => m.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<MenuItem>> GetAvailableAsync()
    {
        return await _context.MenuItems
            .AsNoTracking()
            .Where(m => m.IsAvailable)
            .OrderBy(m => m.Category)
            .ThenBy(m => m.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<MenuItem>> SearchAsync(string? query, MenuCategory? category)
    {
        var items = _context.MenuItems
            .AsNoTracking()
            .Include(m => m.Reviews)
            .Where(m => m.IsAvailable);

        if (category.HasValue)
        {
            items = items.Where(m => m.Category == category.Value);
        }

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = query.Trim();
            items = items.Where(m =>
                m.Name.Contains(term) ||
                (m.Description != null && m.Description.Contains(term)));
        }

        return await items
            .OrderBy(m => m.Category)
            .ThenBy(m => m.Name)
            .ToListAsync();
    }

    public async Task<MenuItem?> GetByIdAsync(int id)
    {
        return await _context.MenuItems.FindAsync(id);
    }

    public async Task<MenuItem> CreateAsync(MenuItem item)
    {
        _context.MenuItems.Add(item);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Created menu item {Id}: {Name}", item.Id, item.Name);
        return item;
    }

    public async Task UpdateAsync(MenuItem item)
    {
        _context.MenuItems.Update(item);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Updated menu item {Id}: {Name}", item.Id, item.Name);
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _context.MenuItems.FindAsync(id);
        if (item is not null)
        {
            _context.MenuItems.Remove(item);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Deleted menu item {Id}", id);
        }
    }
}
