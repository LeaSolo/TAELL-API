using ApiAngularProject.Models;

namespace ApiAngularProject.Interfaces
{
    public interface ICartRepository
    {
        Task AddItemToCartAsync(int cartId, int giftId, int quantity);
        Task<Cart> CreateCartAsync(int userId);
        Task<Cart?> GetCartByIdAsync(int cartId);
        Task<Cart?> GetCartByUserIdAsync(int userId);
        Task SaveAsync();
      
        // אלו השורות החדשות שצריך לוודא שיש:
        Task UpdateItemQuantityAsync(int cartItemId, int quantity);
        Task RemoveItemAsync(int cartItemId);
        Task<CartItem?> GetCartItemByIdAsync(int itemId);
        Task UpdateCartItemAsync(CartItem item);
    }
}