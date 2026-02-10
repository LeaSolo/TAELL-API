using ApiAngularProject.Interfaces;
using ApiAngularProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ApiAngularProject.Controllers
{
    [ApiController]
    [Route("api/gifts")]
    public class GiftController : ControllerBase
    {
        private readonly IGiftService _giftService;
        public GiftController(IGiftService giftService)
        {
            _giftService = giftService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllGifts()
        {
            var gifts = await _giftService.GetAllGifts();
            return Ok(gifts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetGiftById(int id)
        {
            var gift = await _giftService.GetGiftById(id);
            if (gift == null)
                return NotFound();
            return Ok(gift);
        }
      
        [HttpPost]
        public async Task<IActionResult> CreateGift([FromBody] Gift gift)
        {
            var createdGift = await _giftService.CreateGift(gift);
            return CreatedAtAction(
                nameof(GetGiftById),
                new { id = createdGift.Id },
                createdGift
            );


        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGift(int id, [FromBody] Gift gift)
        {
            if (id != gift.Id)
                return BadRequest();
            var updatedGift = await _giftService.UpdateGift(gift);
            if (updatedGift == null)
                return NotFound();
            return Ok(updatedGift);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGift(int id)
        {
            var result = await _giftService.DeleteGift(id);
            if (!result)
                return NotFound();
            return NoContent();
        }
        [HttpPut("{giftId}/winner/{userId}")]
        public async Task<IActionResult> SetWinner(int giftId, int userId)
        {
            var result = await _giftService.SetWinnerAsync(giftId, userId);
            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchGifts(
    string? giftName,
    string? donorName,
    int? minBuyers)
        {
            await _giftService.SearchGiftsAsync(giftName, donorName, minBuyers);
            return Ok();
        }
      
        [HttpGet("sorted")]
        public async Task<IActionResult> GetSortedGifts([FromQuery] string sortBy)
        {
            // sortBy יכול להיות "price_asc", "price_desc", "name" וכו'
            var gifts = await _giftService.GetSortedGiftsAsync(sortBy);
            return Ok(gifts);
        }

    }
}
