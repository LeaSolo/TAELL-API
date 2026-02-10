using ApiAngularProject.Interfaces;
using ApiAngularProject.Models;
using ApiAngularProject.Repositories;
using ApiAngularProject.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static ApiAngularProject.DTO.DonorDto;



namespace ApiAngularProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DonorController : ControllerBase
    {
        private readonly IDonorService _donorService;
        public DonorController(IDonorService donorService)
        {
            _donorService = donorService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllDonors()
        {
            var donors = await _donorService.GetAllDonors();
            return Ok(donors);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDonorById(int id)
        {
            var donors = await _donorService.GetAllDonors();
            var donor = donors.FirstOrDefault(d => d.Id == id);
            if (donor == null)
                return NotFound();
            return Ok(donor);
        }
      
        [HttpGet("filter")]
        public async Task<IActionResult> FilterDonors(
    string? name,
    string? email,
    string? giftName)
        {
            var donors = await _donorService.FilterDonorsAsync(name, email, giftName);
            return Ok(donors);
        }


        [HttpPost]
        public async Task<IActionResult> CreateDonor([FromBody] CraeteDonorsDto dto)
        {
            var createdDonor = await _donorService.CreateDonor(dto);

            return CreatedAtAction(
                nameof(GetDonorById),
                new { id = createdDonor.Id },
                createdDonor
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDonor(int id, [FromBody] Donor donor)
        {
            if (id != donor.Id)
                return BadRequest();
            var updatedDonor = await _donorService.UpdateDonor(new DTO.DonorDto.UpdateDonorDto
            {
                Id = donor.Id,
                Name = donor.Name,
                Email = donor.Email,
                Phone = donor.Phone
            });
            if (updatedDonor == null)
                return NotFound();
            return Ok(updatedDonor);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDonor(int id)
        {
            var result = await _donorService.DeleteDonorAsync(id);
            if (!result)
                return NotFound();
            return NoContent();
        }

    }
}
