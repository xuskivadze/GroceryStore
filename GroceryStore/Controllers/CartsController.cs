using GroceryStore.Dto;
using GroceryStore.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GroceryStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartsController : ControllerBase
    {
        private readonly ICartService _service;

        public CartsController(ICartService service)
        {
            _service = service;
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserCart(int userId)
        {
            var cart = await _service.GetUserCartAsync(userId);
            if (cart == null) return NotFound(new { message = "Cart not found for this user" });
            return Ok(cart);
        }

        [HttpPost("user/{userId}/add")]
        public async Task<IActionResult> AddToCart(int userId, [FromBody] AddToCartDto dto)
        {
            await _service.AddToCartAsync(userId, dto.ProductId, dto.Quantity);
            return Ok(new { message = "Product added to cart successfully" });
        }

        [HttpPut("user/{userId}/item/{productId}/quantity")]
        public async Task<IActionResult> UpdateQuantity(int userId, int productId, [FromQuery] int quantity)
        {
            if (quantity <= 0) return BadRequest(new { message = "Quantity must be greater than 0" });

            await _service.UpdateQuantityAsync(userId, productId, quantity);
            return NoContent();
        }

        [HttpDelete("user/{userId}/item/{productId}")]
        public async Task<IActionResult> Remove(int userId, int productId)
        {
            await _service.RemoveFromCartAsync(userId, productId);
            return NoContent();
        }

        [HttpDelete("user/{userId}/clear")]
        public async Task<IActionResult> ClearCart(int userId)
        {
            await _service.ClearCartAsync(userId);
            return NoContent();
        }
    }

    public class AddToCartDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}