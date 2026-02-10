using ApiAngularProject.Models;

namespace ApiAngularProject.Interfaces
{
    public interface IGiftRepository
    {
        Task<Gift> CreateAsync(Gift gift);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Gift>> GetAllAsync();
        Task<Gift?> GetByIdAsync(int id);
        Task<IEnumerable<Gift>> GetGiftsSortedAsync(string sortBy);
        Task<IEnumerable<Gift>> SearchGiftsAsync(string? giftName, string? donorName, int? minBuyers);

        Task UpdateAsync(Gift gift);
    }
}