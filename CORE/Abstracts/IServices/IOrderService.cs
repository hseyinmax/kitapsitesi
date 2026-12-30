using CORE.Concretes.DTOs;
using CORE.Concretes.Entities;
using CORE.Utils;

namespace CORE.Abstracts.IServices
{
    public interface IOrderService
    {
        IEnumerable<Order> GetOrders();
        IEnumerable<Order> GetOrdersByUser(string userId);
        Task<Reply> CreateOrderAsync(string userId, OrderCreateDto dto, Dictionary<int, int> cart);
    }
}
