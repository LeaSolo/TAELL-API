using ApiAngularProject.Models;

namespace ApiAngularProject.Interfaces
{
    public interface IPurchaseService
    {
        Task<Purchase> CreatePurchaseAsync(int cartId, int userId);
        Task<List<Purchase>> GetAllPurchasesAsync();
        Task<Purchase?> GetPurchaseByCartIdAsync(int cartId);
        Task<List<Purchase>> GetPurchasesByUserAsync(int userId);
    }
}