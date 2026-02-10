using ApiAngularProject.Models;

using ApiAngularProject.Interfaces;

namespace ApiAngularProject.Services
{
    public class GiftService : IGiftService
    {
        private readonly IGiftRepository _giftRepository;
        private readonly ILogger<GiftService> _logger;
        public GiftService(IGiftRepository giftRepository, ILogger<GiftService> logger)
        {
            _giftRepository = giftRepository;
            _logger = logger;
        }
        public async Task<IEnumerable<Gift>> GetAllGifts()
        {
            return await _giftRepository.GetAllAsync();
        }
        public async Task<Gift?> GetGiftById(int id)
        {
            return await _giftRepository.GetByIdAsync(id);
        }
        public async Task<Gift> CreateGift(Gift gift)
        {
            return await _giftRepository.CreateAsync(gift);
        }
        public async Task<Gift?> UpdateGift(Gift gift)
        {
            var existingGift = await _giftRepository.GetByIdAsync(gift.Id);
            if (existingGift == null)
            {
                return null;
            }
            existingGift.Name = gift.Name;
            existingGift.TicketPrice = gift.TicketPrice;
            existingGift.CategoryId = gift.CategoryId;
            existingGift.DonorId = gift.DonorId;
            existingGift.ImageUrl = gift.ImageUrl;
            await _giftRepository.UpdateAsync(existingGift);
            return existingGift;
        }
        public async Task<bool> DeleteGift(int id)
        {
            return await _giftRepository.DeleteAsync(id);
        }

        public async Task<bool> SetWinnerAsync(int giftId, int userId)
        {
            
            var gift = await _giftRepository.GetByIdAsync(giftId);
            if (gift == null) return false;

            if (gift.WinnerId != null)
                throw new Exception("כבר הוגרל מנצח למתנה זו");

            gift.WinnerId = userId;
            await _giftRepository.UpdateAsync(gift);

            return true;

        }
        public async Task<IEnumerable<Gift>> SearchGiftsAsync(string? giftName,
          string? donorName,
          int? minBuyers)

        {
            return await _giftRepository.SearchGiftsAsync(giftName, donorName, minBuyers);
        }
        public async Task<IEnumerable<Gift>> GetSortedGiftsAsync(string sortBy)
        {
            return await _giftRepository.GetGiftsSortedAsync(sortBy);
        }

        Task IGiftService.SearchGiftsAsync(string? giftName, string? donorName, int? minBuyers)
        {
            return SearchGiftsAsync(giftName, donorName, minBuyers);
        }

        public Task<IEnumerable<Gift>> GetGiftsSortedAsync(string sortBy)
        {
            throw new NotImplementedException();
        }

        Task<object?> IGiftService.GetSortedGiftsAsync(string sortBy)
        {
            throw new NotImplementedException();
        }
    }
}