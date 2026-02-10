using ApiAngularProject.DTO;
using ApiAngularProject.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<CartResponseDto>> GetCartByUserId(int userId)
    {
        var cart = await _cartService.GetOrCreateCartAsync(userId);
        return Ok(cart);
    }

    [HttpPost("user/{userId}/items")]
    public async Task<IActionResult> AddItemToCart(int userId, [FromBody] AddCartItemDto dto)
    {
        try
        {
            await _cartService.AddItemToCartAsync(userId, dto);
            return Ok(new { message = "Item added successfully" });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("item/{cartItemId}")]
    public async Task<IActionResult> UpdateQuantity(int cartItemId, [FromBody] UpdateCartItemQuantityDto dto, [FromQuery] int userId)
    {
        try
        {
            await _cartService.UpdateQuantityAsync(cartItemId, dto.Quantity, userId);
            return Ok(new { message = "Quantity updated" });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("item/{cartItemId}")]
    public async Task<IActionResult> RemoveItem(int cartItemId, [FromQuery] int userId)
    {
        try
        {
            await _cartService.RemoveItemAsync(cartItemId, userId);
            return Ok(new { message = "Item removed successfully" });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}