using ApiAngularProject.DTO;
using ApiAngularProject.Interfaces;
using ApiAngularProject.Models;

namespace ProjectApi_Angular.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly ILogger<CartService> _logger;
        private readonly IPurchaseRepository _purchaseRepository; // שימוש בממשק

        public CartService(ICartRepository cartRepository, ILogger<CartService> logger, IPurchaseRepository purchaseRepository)
        {
            _cartRepository = cartRepository;
            _logger = logger;
            _purchaseRepository = purchaseRepository;
        }

        public async Task<CartResponseDto> GetOrCreateCartAsync(int userId)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null)
            {
                cart = await _cartRepository.CreateCartAsync(userId);
                _logger.LogInformation("Created new cart for user {UserId}", userId);
            }
            return MapCartToDto(cart);
        }

        public async Task<CartResponseDto?> GetCartByUserIdAsync(int userId)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            return cart != null ? MapCartToDto(cart) : null;
        }

        public async Task AddItemToCartAsync(int userId, AddCartItemDto dto)
        {
            if (dto.Quantity <= 0) throw new ArgumentException("Quantity must be positive");

            var cart = await _cartRepository.GetCartByUserIdAsync(userId)
                       ?? await _cartRepository.CreateCartAsync(userId);

            // בדיקה אם הסל נרכש לפני שמוסיפים פריט חדש
            if (await _purchaseRepository.PurchaseExistsForCartAsync(cart.Id))
                throw new Exception("Cannot add items to a purchased cart.");

            await _cartRepository.AddItemToCartAsync(cart.Id, dto.GiftId, dto.Quantity);
        }

        public async Task UpdateQuantityAsync(int cartItemId, int newQuantity, int userId)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null) throw new Exception("Cart not found");

            if (await _purchaseRepository.PurchaseExistsForCartAsync(cart.Id))
                throw new Exception("Cannot update quantity. This cart has already been purchased.");

            if (newQuantity <= 0) throw new Exception("Quantity must be at least 1");

            await _cartRepository.UpdateItemQuantityAsync(cartItemId, newQuantity);
        }

        public async Task RemoveItemAsync(int cartItemId, int userId)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null) throw new Exception("Cart not found");

            if (await _purchaseRepository.PurchaseExistsForCartAsync(cart.Id))
                throw new Exception("Cannot modify a purchased cart.");

            await _cartRepository.RemoveItemAsync(cartItemId);
        }

        private CartResponseDto MapCartToDto(Cart cart)
        {
            return new CartResponseDto
            {
                CartId = cart.Id,
                Items = cart.Items?.Select(i => new CartItemResponseDto
                {
                    CartItemId = i.Id,
                    GiftId = i.GiftId,
                    GiftName = i.Gift?.Name ?? "Unknown",
                    GiftPrice = i.Gift?.TicketPrice ?? 0,
                    Quantity = i.Quantity
                }).ToList() ?? new List<CartItemResponseDto>()
            };
        }
    }
}