using ApiAngularProject.DTO;
using ApiAngularProject.Repositories; // Add this line if IUserRepository is in this namespace

public class RaffleService : IRaffleService
{
    private readonly IRaffleRepository _raffleRepository;
    private readonly IUserRepository _userRepository;

    public RaffleService(IRaffleRepository raffleRepository, IUserRepository userRepository)
    {
        _raffleRepository = raffleRepository;
        _userRepository = userRepository;
    }

    public async Task<RaffleDto> RaffleGiftAsync(int giftId)
    {
        // 1️⃣ הבאת המתנה
        var gift = await _raffleRepository.GetGiftForRaffleAsync(giftId);

        if (gift == null)
            throw new Exception("מתנה לא נמצאה");

        if (gift.WinnerId != null)
            throw new Exception("כבר בוצעה הגרלה למתנה זו");

        // 2️⃣ הבאת כל הכרטיסים (משתתפים) למתנה
        var tickets = await _raffleRepository.GetTicketsForGiftAsync(giftId);

        if (!tickets.Any())
            throw new Exception("אין משתתפים להגרלה");

        // 3️⃣ בחירת זוכה אקראי
        var winnerUserId = tickets[new Random().Next(tickets.Count)];
        gift.WinnerId = winnerUserId;

        // 4️⃣ שמירה
        await _raffleRepository.SaveAsync();

        // 5️⃣ החזרת DTO
        var winner = await _userRepository.GetByIdAsync(winnerUserId);

        return new RaffleDto
        {
            GiftId = gift.Id,
            GiftName = gift.Name,
            WinnerUserId = winnerUserId,
            WinnerName = winner.Name
        };
    }

    public async Task<IEnumerable<RaffleDto>> GetWinnersReportAsync()
    {
        return await _raffleRepository.GetWinnersReportAsync();
    }

    public async Task<decimal> GetTotalIncomeAsync()
    {
        return await _raffleRepository.GetTotalIncomeAsync();
    }
}
