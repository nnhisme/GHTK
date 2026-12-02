using Ghtk.Repository.Abstractions.Entities;

namespace Ghtk.Repository.Abstractions;

public interface IOrderRepository
{
    Task<Order> CreateOrderAsync(Order order);
    Task<Order> FindOrderAsync(string trackingId, string partnerId);
    Task<bool> CancelOrderAsync(string trackingId, string partnerId);
}