using ApiAngularProject.Data;
using ApiAngularProject.Interfaces;
using ApiAngularProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAngularProject.Repositories
{
    public class PurchaseRepository : IPurchaseRepository
    {
        private readonly StoreContext _context;
        public PurchaseRepository(StoreContext context)
        {
            _context = context;
        }
        public async Task AddPurchaseAsync(Purchase purchase)
        {
            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> PurchaseExistsForCartAsync(int cartId)
        {
            return await _context.Purchases
                .AnyAsync(p => p.CartId == cartId);
        }

        public async Task<Purchase?> GetPurchaseByIdAsync(int cartId)
        {
            return await _context.Purchases
                 .Include(p => p.Cart)
                    .ThenInclude(c => c.Items)
                        .ThenInclude(i => i.Gift)
                .FirstOrDefaultAsync(p => p.CartId == cartId);
        }
        public async Task<Purchase?> GetByCartIdAsync(int cartId)
        {
            return await _context.Purchases
                .Include(p => p.Cart)
                    .ThenInclude(c => c.Items)
                        .ThenInclude(i => i.Gift)
                .FirstOrDefaultAsync(p => p.CartId == cartId);
        }


        public async Task<List<Purchase>> GetAllPurchasesAsync()
        {
            return await _context.Purchases
                .Include(p => p.Cart)
                    .ThenInclude(c => c.Items)
                        .ThenInclude(i => i.Gift)
                .ToListAsync();
        }

        public async Task<List<Purchase>> GetByUserIdAsync(int userId)
        {
            return await _context.Purchases
                .Include(p => p.Cart)
                    .ThenInclude(c => c.Items)
                        .ThenInclude(i => i.Gift)
                .Where(p => p.UserId == userId)
                .ToListAsync();
        }


    }
}
