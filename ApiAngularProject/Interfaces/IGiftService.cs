using ApiAngularProject.Models;

namespace ApiAngularProject.Interfaces
{
    public interface IGiftService
    {
        Task<Gift> CreateGift(Gift gift);
        Task<bool> DeleteGift(int id);
        Task<IEnumerable<Gift>> GetAllGifts();
        Task<Gift?> GetGiftById(int id);
        Task SearchGiftsAsync(string? giftName, string? donorName, int? minBuyers);
        Task<IEnumerable<Gift>> GetGiftsSortedAsync(string sortBy);
        Task<bool> SetWinnerAsync(int giftId, int userId);
        Task<Gift?> UpdateGift(Gift gift);
        Task<object?> GetSortedGiftsAsync(string sortBy);
    }
}