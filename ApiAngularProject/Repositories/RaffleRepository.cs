using ApiAngularProject.Data;
using ApiAngularProject.DTO;
using ApiAngularProject.Models;
using ApiAngularProject.Interfaces;
using Microsoft.EntityFrameworkCore;

public class RaffleRepository : IRaffleRepository
{
    private readonly StoreContext _context;

    public RaffleRepository(StoreContext context)
    {
        _context = context;
    }

    // ✔ מביא מתנה + זוכה
    public async Task<Gift?> GetGiftForRaffleAsync(int giftId)
    {
        return await _context.Gifts
            .Include(g => g.Winner)
            .FirstOrDefaultAsync(g => g.Id == giftId);
    }

    // ✔ מביא את כל הכרטיסים (UserId כפול Quantity)
    public async Task<List<int>> GetTicketsForGiftAsync(int giftId)
    {
        var purchases = await _context.Purchases
            .Include(p => p.Cart)
                .ThenInclude(c => c.Items)
            .Where(p => p.Cart.Items.Any(i => i.GiftId == giftId))
            .SelectMany(p =>
                p.Cart.Items
                    .Where(i => i.GiftId == giftId)
                    .Select(i => new { p.UserId, i.Quantity })
            )
            .ToListAsync();   // ✅ כאן async

        return purchases
            .SelectMany(x => Enumerable.Repeat(x.UserId, x.Quantity))
            .ToList();        // ✅ סינכרוני, אין await
    }


    // ✔ דו"ח זוכים
    public async Task<IEnumerable<RaffleDto>> GetWinnersReportAsync()
    {
        return await _context.Gifts
            .Include(g => g.Winner)
            .Where(g => g.WinnerId != null)
            .Select(g => new RaffleDto
            {
                GiftId = g.Id,
                GiftName = g.Name,
                WinnerUserId = g.WinnerId!.Value,
                WinnerName = g.Winner!.Name
            })
            .ToListAsync();
    }

    // ✔ סך הכנסות
    public async Task<decimal> GetTotalIncomeAsync()
    {
        return await _context.Carts
            .SelectMany(c => c.Items)
            .Select(i => i.Quantity * i.Gift.TicketPrice)
            .SumAsync();
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}
