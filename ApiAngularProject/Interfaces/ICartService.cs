using ApiAngularProject.DTO;

namespace ApiAngularProject.Interfaces
{
    public interface ICartService
    {
        Task AddItemToCartAsync(int userId, AddCartItemDto dto);
        Task<CartResponseDto?> GetCartByUserIdAsync(int userId);
        Task<CartResponseDto> GetOrCreateCartAsync(int userId);
        // עדכון: הוספת userId
        Task UpdateQuantityAsync(int cartItemId, int quantity, int userId);
        Task RemoveItemAsync(int cartItemId, int userId);
    }
}