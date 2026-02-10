using ApiAngularProject.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiAngularProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchaseController : ControllerBase
    {
        private readonly IPurchaseService _purchaseService;

        public PurchaseController(IPurchaseService purchaseService)
        {
            _purchaseService = purchaseService;
        }

        // POST: api/Purchase
        [HttpPost]
        public async Task<IActionResult> CreatePurchase(int cartId, int userId)
        {
            try
            {
                var purchase = await _purchaseService.CreatePurchaseAsync(cartId, userId);
                return Ok(purchase);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/Purchase/cart/5
        [HttpGet("cart/{cartId}")]
        public async Task<IActionResult> GetByCartId(int cartId)
        {
            var purchase = await _purchaseService.GetPurchaseByCartIdAsync(cartId);
            if (purchase == null)
                return NotFound();

            return Ok(purchase);
        }

        // GET: api/Purchase/user/3
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var purchases = await _purchaseService.GetPurchasesByUserAsync(userId);
            return Ok(purchases);
        }

        // GET: api/Purchase
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var purchases = await _purchaseService.GetAllPurchasesAsync();
            return Ok(purchases);
        }
    }
}