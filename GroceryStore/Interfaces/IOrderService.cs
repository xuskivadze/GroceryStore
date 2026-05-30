using GroceryStore.Dto;

namespace GroceryStore.Interfaces
{
    public interface IOrderService
    {
        Task CreateOrderAsync(int userId);
        Task<List<OrderDto>> GetUserOrdersAsync(int userId);
        Task UpdateOrderStatusAsync(int orderId, string status);
    }
}
