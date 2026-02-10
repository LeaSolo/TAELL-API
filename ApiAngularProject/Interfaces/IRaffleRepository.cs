using ApiAngularProject.DTO;
using ApiAngularProject.Models;

public interface IRaffleRepository
{
    Task<Gift?> GetGiftForRaffleAsync(int giftId);
    Task<List<int>> GetTicketsForGiftAsync(int giftId);
    Task<decimal> GetTotalIncomeAsync();
    Task<IEnumerable<RaffleDto>> GetWinnersReportAsync();
    Task SaveAsync();
}