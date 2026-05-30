using AutoMapper;
using GroceryStore.Dto;
using GroceryStore.Entities;
using GroceryStore.Interfaces;

namespace GroceryStore.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public OrderService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task CreateOrderAsync(int userId)
        {
            var carts = await _uow.Carts.GetAllAsync();
            var cart = carts.FirstOrDefault(x => x.UserId == userId)
                ?? throw new Exception("Cart not found");

            var allCartItems = await _uow.CartItems.GetAllAsync();
            var userCartItems = allCartItems.Where(x => x.CartId == cart.Id).ToList();

            if (!userCartItems.Any()) throw new Exception("Cart is empty");

            var products = await _uow.Products.GetAllAsync();

            foreach (var cartItem in userCartItems)
            {
                cartItem.Product = products.FirstOrDefault(p => p.Id == cartItem.ProductId);
                if (cartItem.Product == null) throw new Exception("Product data missing");
            }

            decimal total = userCartItems.Sum(x => x.Quantity * x.Product.Price);

            var order = new Order
            {
                UserId = userId,
                Status = OrderStatus.Pending,
                TotalPrice = total,
                OrderItems = new List<OrderItem>()
            };

            foreach (var cartItem in userCartItems)
            {
                if (cartItem.Product.StockQuantity < cartItem.Quantity)
                    throw new Exception($"Not enough stock for product: {cartItem.Product.Name}");

                cartItem.Product.StockQuantity -= cartItem.Quantity;
                _uow.Products.Update(cartItem.Product);

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    Price = cartItem.Product.Price
                });

                _uow.CartItems.Delete(cartItem);
            }

            await _uow.Orders.AddAsync(order);
            await _uow.SaveAsync();
        }

        public async Task<List<OrderDto>> GetUserOrdersAsync(int userId)
        {
            var allOrders = await _uow.Orders.GetAllAsync();
            var userOrders = allOrders.Where(x => x.UserId == userId).ToList();

            var allOrderItems = await _uow.OrderItems.GetAllAsync();

            foreach (var order in userOrders)
            {
                order.OrderItems = allOrderItems.Where(oi => oi.OrderId == order.Id).ToList();
            }

            return _mapper.Map<List<OrderDto>>(userOrders);
        }

        public async Task UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _uow.Orders.GetByIdAsync(orderId)
                ?? throw new Exception("Order not found");

            if (Enum.TryParse<OrderStatus>(status, true, out var parsedStatus))
            {
                order.Status = parsedStatus;
                _uow.Orders.Update(order);
                await _uow.SaveAsync();
            }
            else
            {
                throw new Exception("Invalid order status");
            }
        }
    }
}