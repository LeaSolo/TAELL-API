
using ApiAngularProject.Interfaces;
using ApiAngularProject.Models;

namespace ApiAngularProject.Services
{
    public class PurchaseService : IPurchaseService
    {
        private readonly IPurchaseRepository _purchaseRepository;
        public PurchaseService(IPurchaseRepository purchaseRepository)
        {
            _purchaseRepository = purchaseRepository;
        }

        public async Task<Purchase> CreatePurchaseAsync(int cartId, int userId)
        {
            var exists = await _purchaseRepository.PurchaseExistsForCartAsync(cartId);
            if (exists)
                throw new Exception("Purchase already exists for this cart");

            var purchase = new Purchase
            {
                CartId = cartId,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _purchaseRepository.AddPurchaseAsync(purchase);
            return purchase;
        }
        public async Task<Purchase?> GetPurchaseByCartIdAsync(int cartId)
        {
            return await _purchaseRepository.GetByCartIdAsync(cartId);
        }
        public async Task<List<Purchase>> GetPurchasesByUserAsync(int userId)
        {
            return await _purchaseRepository.GetByUserIdAsync(userId);
        }
        public async Task<List<Purchase>> GetAllPurchasesAsync()
        {
            return await _purchaseRepository.GetAllPurchasesAsync();
        }
    }
}
