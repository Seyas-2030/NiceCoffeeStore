using Microsoft.EntityFrameworkCore;
using NiceCoffee.Data;
using NiceCoffee.Models.Entities;
using NiceCoffee.Models.ViewModels;
using NiceCoffee.Services.Interfaces;

namespace NiceCoffee.Services;

/// <summary>
/// Implementation of <see cref="IOrderService"/> using EF Core.
/// </summary>
public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<OrderService> _logger;

    public OrderService(ApplicationDbContext context, ILogger<OrderService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PaginatedList<Order>> GetOrdersAsync(
        string userId, int pageIndex, int pageSize)
    {
        var query = _context.Orders
            .Include(o => o.MenuItem)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt);

        return await PaginatedList<Order>.CreateAsync(query, pageIndex, pageSize);
    }

    public async Task<PaginatedList<Order>> GetAllOrdersAsync(
        OrderStatus? statusFilter, int pageIndex, int pageSize)
    {
        var query = _context.Orders
            .Include(o => o.User)
            .Include(o => o.MenuItem)
            .AsQueryable();

        if (statusFilter.HasValue)
        {
            query = query.Where(o => o.Status == statusFilter.Value);
        }

        query = query.OrderByDescending(o => o.CreatedAt);
        return await PaginatedList<Order>.CreateAsync(query, pageIndex, pageSize);
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.MenuItem)
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<Order> CreateAsync(Order order)
    {
        order.CreatedAt = DateTime.UtcNow;
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Created order {Id} for user {UserId}", order.Id, order.UserId);
        return order;
    }

    public async Task UpdateAsync(Order order)
    {
        _context.Orders.Update(order);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Updated order {Id}", order.Id);
    }

    public async Task<Order?> UpdateStatusAsync(int orderId, OrderStatus newStatus)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order is null) return null;

        order.Status = newStatus;
        await _context.SaveChangesAsync();
        _logger.LogInformation("Updated order {Id} status to {Status}", orderId, newStatus);
        return order;
    }

    public async Task DeleteAsync(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order is not null)
        {
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Deleted order {Id}", id);
        }
    }

    public async Task<bool> IsOwnerAsync(int orderId, string userId)
    {
        return await _context.Orders
            .AnyAsync(o => o.Id == orderId && o.UserId == userId);
    }
}
