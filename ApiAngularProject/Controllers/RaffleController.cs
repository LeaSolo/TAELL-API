using ApiAngularProject.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiAngularProject.Controllers
{
    [ApiController]
    [Route("api/raffles")]
  
    public class RaffleController : ControllerBase
    {
        private readonly IRaffleService _raffleService;

        public RaffleController(IRaffleService raffleService)
        {
            _raffleService = raffleService;
        }

        // הגרלה למתנה
        [HttpPost("{giftId}")]
        public async Task<IActionResult> RaffleGift(int giftId)
        {
            return Ok(await _raffleService.RaffleGiftAsync(giftId));
        }

        // דוח זוכים
        [HttpGet("winners")]
        public async Task<IActionResult> WinnersReport()
        {
            return Ok(await _raffleService.GetWinnersReportAsync());
        }

        // דוח הכנסות
        [HttpGet("income")]
        public async Task<IActionResult> IncomeReport()
        {
            var income = await _raffleService.GetTotalIncomeAsync();
            return Ok(new { TotalIncome = income });
        }
    }

}
