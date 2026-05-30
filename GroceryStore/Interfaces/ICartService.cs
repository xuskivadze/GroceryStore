using GroceryStore.Dto;

namespace GroceryStore.Interfaces
{
    public interface ICartService
    {
        Task<CartDto> GetUserCartAsync(int userId);
        Task AddToCartAsync(int userId, int productId, int quantity);
        Task RemoveFromCartAsync(int userId, int productId);
        Task UpdateQuantityAsync(int userId, int productId, int quantity);
        Task ClearCartAsync(int userId);
    }
}
