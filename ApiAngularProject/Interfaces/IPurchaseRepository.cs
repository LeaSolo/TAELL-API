using ApiAngularProject.Models;

namespace ApiAngularProject.Interfaces
{
    public interface IPurchaseRepository
    {
        Task AddPurchaseAsync(Purchase purchase);
        Task<List<Purchase>> GetAllPurchasesAsync();
        Task<Purchase?> GetByCartIdAsync(int cartId);
        Task<List<Purchase>> GetByUserIdAsync(int userId);
        Task<Purchase?> GetPurchaseByIdAsync(int cartId);
        Task<bool> PurchaseExistsForCartAsync(int cartId);
    }
}