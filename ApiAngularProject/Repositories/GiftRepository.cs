using ApiAngularProject.Data;
using ApiAngularProject.Interfaces;
using ApiAngularProject.Models;
using Microsoft.EntityFrameworkCore;


namespace ApiAngularProject.Repositories
{
    public class GiftRepository : IGiftRepository
    {
        private readonly StoreContext _context;
        public GiftRepository(StoreContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Gift>> GetAllAsync()
        {
            return await _context.Gifts
                 .Include(g => g.Category)
                 .Include(g => g.Donor)
                 .Include(g => g.Purchases)
                 .ToListAsync();

        }
        public async Task<Gift?> GetByIdAsync(int id)
        {
            return await _context.Gifts
               .Include(g => g.Purchases)
                  .ThenInclude(p => p.User)
               .Include(g => g.Donor)
               .Include(g => g.Category)
               .Include(g => g.Winner)
               
               .FirstOrDefaultAsync(g => g.Id == id);
        }
        public async Task<Gift> CreateAsync(Gift gift)
        {
            _context.Gifts.Add(gift);
            await _context.SaveChangesAsync();
            return gift;

        }
        public async Task UpdateAsync(Gift gift)
        {
            _context.Gifts.Update(gift);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var gift = await _context.Gifts.FindAsync(id);
            if (gift == null) return false;

            _context.Gifts.Remove(gift);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Gift>> SearchGiftsAsync(
    string? giftName,
    string? donorName,
    int? minBuyers)
        {
            var query = _context.Gifts
                .Include(g => g.Donor)
                .Include(g => g.Purchases)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(giftName))
                query = query.Where(g => g.Name.Contains(giftName));

            if (!string.IsNullOrWhiteSpace(donorName))
                query = query.Where(g => g.Donor.Name.Contains(donorName));

            if (minBuyers.HasValue)
                query = query.Where(g => g.Purchases.Count >= minBuyers);

            return await query.ToListAsync();
        }
        public async Task<IEnumerable<Gift>> GetGiftsSortedAsync(string sortBy)
        {
            var query = _context.Gifts
                .Include(g => g.Purchases)
                .AsQueryable();

            return sortBy switch
            {
                "price" => await query.OrderByDescending(g => g.TicketPrice).ToListAsync(),
                "popular" => await query.OrderByDescending(g => g.Purchases.Count).ToListAsync(),
                _ => await query.ToListAsync()
            };
        }

    }
}
     