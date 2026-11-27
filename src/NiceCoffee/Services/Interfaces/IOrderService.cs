using NiceCoffee.Models.Entities;
using NiceCoffee.Models.ViewModels;

namespace NiceCoffee.Services.Interfaces;

/// <summary>
/// Service for managing customer and admin orders.
/// </summary>
public interface IOrderService
{
    Task<PaginatedList<Order>> GetOrdersAsync(string userId, int pageIndex, int pageSize);
    Task<PaginatedList<Order>> GetAllOrdersAsync(OrderStatus? statusFilter, int pageIndex, int pageSize);
    Task<Order?> GetByIdAsync(int id);
    Task<Order> CreateAsync(Order order);
    Task UpdateAsync(Order order);
    Task<Order?> UpdateStatusAsync(int orderId, OrderStatus newStatus);
    Task DeleteAsync(int id);
    Task<bool> IsOwnerAsync(int orderId, string userId);
}
