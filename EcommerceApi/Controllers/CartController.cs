using EcommerceApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EcommerceApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly CartService _cartService;

        public CartController(CartService cartService)
        {
            _cartService = cartService;
        }

        private string GetUserId() =>
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var items = await _cartService.GetCartItems(GetUserId());
            return Ok(items);
        }

        [HttpPost("{productId}")]
        public async Task<IActionResult> Add(int productId, [FromQuery] int quantity = 1)
        {
            await _cartService.AddToCart(GetUserId(), productId, quantity);
            return Ok("Added to cart");
        }

        [HttpDelete("{productId}")]
        public async Task<IActionResult> Remove(int productId)
        {
            await _cartService.RemoveFromCart(GetUserId(), productId);
            return Ok("Removed from cart");
        }

        [HttpDelete]
        public async Task<IActionResult> Clear()
        {
            await _cartService.ClearCart(GetUserId());
            return Ok("Cart cleared");
        }
    }
}
