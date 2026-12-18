using E_Commerce_API.Data;
using E_Commerce_API.Dtos;
using E_Commerce_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace E_Commerce_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly APIContext _context;

        public CartController(APIContext context)
        {
            _context = context;
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddItem(AddCartItemDto request)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdValue, out var userId))
            {
                return Unauthorized();
            }

            var product = await _context.Products.FindAsync(request.ProductId);
            if (product == null)
            {
                return NotFound("Product not found.");
            }

            var cart = await _context.Carts.SingleOrDefaultAsync(cart => cart.UserId == userId);
            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            var cartItem = await _context.CartItems
                .SingleOrDefaultAsync(item => item.CartId == cart.CartId && item.ProductId == product.ProductId);

            var newQuantity = (cartItem?.Quantity ?? 0) + request.Quantity;
            if (newQuantity > 100)
            {
                return BadRequest("A product quantity in the cart cannot exceed 100.");
            }

            if (cartItem == null)
            {
                cartItem = new CartItem
                {
                    CartId = cart.CartId,
                    ProductId = product.ProductId,
                    Quantity = request.Quantity
                };
                _context.CartItems.Add(cartItem);
            }
            else
            {
                cartItem.Quantity = newQuantity;
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                cartItem.CartItemId,
                cartItem.ProductId,
                product.ProductName,
                cartItem.Quantity,
                UnitPrice = product.ProductPrice,
                LineTotal = product.ProductPrice * cartItem.Quantity
            });
        }

        [HttpGet("items")]
        public async Task<IActionResult> GetItems()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdValue, out var userId))
            {
                return Unauthorized();
            }

            var cart = await _context.Carts.SingleOrDefaultAsync(cart => cart.UserId == userId);
            if (cart == null)
            {
                return NotFound("Cart not found.");
            }

            var cartItems = await _context.CartItems
                .Where(item => item.CartId == cart.CartId)
                .Select(item => new
                {
                    item.CartItemId,
                    item.ProductId,
                    Quantity = item.Quantity
                })
                .ToListAsync();

            return Ok(cartItems);
        }

        [HttpPut("items/{cartItemId}")]
        public async Task<IActionResult> UpdateItem(int cartItemId, UpdateCartItemDto request)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdValue, out var userId))
            {
                return Unauthorized();
            }

            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem == null)
            {
                return NotFound("Item not found.");
            }

            var product = await _context.Products.FindAsync(cartItem.ProductId);
            if (product == null)
            {
                return NotFound("Product not found.");
            }

            var newQuantity = request.Quantity;
            if (newQuantity > 100)
            {
                return BadRequest("A product quantity in the cart cannot exceed 100.");
            }

            cartItem.Quantity = newQuantity;
            cartItem.Cart.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                cartItem.CartItemId,
                cartItem.ProductId,
                product.ProductName,
                cartItem.Quantity,
                UnitPrice = product.ProductPrice,
                LineTotal = product.ProductPrice * cartItem.Quantity
            });
        }
    }
}
