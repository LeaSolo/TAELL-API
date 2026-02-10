using ApiAngularProject.DTO;

public interface IRaffleService
{
    Task<decimal> GetTotalIncomeAsync();
    Task<IEnumerable<RaffleDto>> GetWinnersReportAsync();
    Task<RaffleDto> RaffleGiftAsync(int giftId);
}