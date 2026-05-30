using AutoMapper;
using GroceryStore.Dto;
using GroceryStore.Entities;
using GroceryStore.Interfaces;

namespace GroceryStore.Services
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public CartService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<CartDto> GetUserCartAsync(int userId)
        {
            var carts = await _uow.Carts.GetAllAsync();
            var cart = carts.FirstOrDefault(x => x.UserId == userId);

            if (cart == null) return null;

            var allItems = await _uow.CartItems.GetAllAsync();
            var cartItems = allItems.Where(x => x.CartId == cart.Id).ToList();

            var products = await _uow.Products.GetAllAsync();

            foreach (var item in cartItems)
            {
                item.Product = products.FirstOrDefault(p => p.Id == item.ProductId);
            }

            cart.CartItems = cartItems;

            return _mapper.Map<CartDto>(cart);
        }

        public async Task AddToCartAsync(int userId, int productId, int quantity)
        {
            var carts = await _uow.Carts.GetAllAsync();
            var cart = carts.FirstOrDefault(x => x.UserId == userId)
                ?? throw new Exception("Cart not found");

            var items = await _uow.CartItems.GetAllAsync();
            var existingItem = items.FirstOrDefault(x => x.CartId == cart.Id && x.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                _uow.CartItems.Update(existingItem);
            }
            else
            {
                var item = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = quantity
                };
                await _uow.CartItems.AddAsync(item);
            }

            await _uow.SaveAsync();
        }

        public async Task RemoveFromCartAsync(int userId, int productId)
        {
            var carts = await _uow.Carts.GetAllAsync();
            var cart = carts.FirstOrDefault(x => x.UserId == userId)
                ?? throw new Exception("Cart not found");

            var items = await _uow.CartItems.GetAllAsync();
            var item = items.FirstOrDefault(x => x.CartId == cart.Id && x.ProductId == productId);

            if (item != null)
            {
                _uow.CartItems.Delete(item);
                await _uow.SaveAsync();
            }
        }

        public async Task UpdateQuantityAsync(int userId, int productId, int quantity)
        {
            var carts = await _uow.Carts.GetAllAsync();
            var cart = carts.FirstOrDefault(x => x.UserId == userId)
                ?? throw new Exception("Cart not found");

            var items = await _uow.CartItems.GetAllAsync();
            var item = items.FirstOrDefault(x => x.CartId == cart.Id && x.ProductId == productId);

            if (item != null)
            {
                item.Quantity = quantity;
                _uow.CartItems.Update(item);
                await _uow.SaveAsync();
            }
        }

        public async Task ClearCartAsync(int userId)
        {
            var carts = await _uow.Carts.GetAllAsync();
            var cart = carts.FirstOrDefault(x => x.UserId == userId);

            if (cart != null)
            {
                var items = await _uow.CartItems.GetAllAsync();
                foreach (var item in items.Where(x => x.CartId == cart.Id))
                {
                    _uow.CartItems.Delete(item);
                }
                await _uow.SaveAsync();
            }
        }
    }
}