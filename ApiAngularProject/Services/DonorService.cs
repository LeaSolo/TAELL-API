
using ApiAngularProject.DTO;
using ApiAngularProject.Interfaces;
using ApiAngularProject.Models;
using ApiAngularProject.Repositories;
using static ApiAngularProject.DTO.DonorDto;


namespace ApiAngularProject.Services
{
    public class DonorService : IDonorService
    {
       private readonly IDonorRepository _donorRepository;
        public DonorService(IDonorRepository donorRepository)
        {
            _donorRepository = donorRepository;
        }
        public async Task<Donor> CreateDonor(CraeteDonorsDto donorDto)
        {
            var donor = new Donor
            {
                Name = donorDto.Name,
                Email = donorDto.Email,
                Phone = donorDto.Phone,
                Gifts = donorDto.Gifts.Select(g => new Gift
                {
                    Name = g.Name,
                    TicketPrice = g.TicketPrice,
                    ImageUrl = g.ImageUrl,
                    Category = new Category
                    {
                        Name = g.Category.Name
                    }
                }).ToList()
            };
            return await _donorRepository.CreateDonor(donor);
        }
        public async Task<bool> DeleteDonorAsync(int id)
        {
            return await _donorRepository.DeleteDonorAsync(id);
        }
        public async Task<IEnumerable<Donor>> FilterDonorsAsync(string? name = null, string? email = null, string? giftName = null)
        {
            return await _donorRepository.FilterDonorsAsync(name, email, giftName);
        }
        public async Task<IEnumerable<Donor>> GetAllDonors()
        {
            return await _donorRepository.GetAllDonors();
        }
        public async Task<Donor?> UpdateDonor(UpdateDonorDto donorDto)
        {
            var donor = new Donor
            {
                Id = donorDto.Id,
                Name = donorDto.Name,
                Email = donorDto.Email,
                Phone = donorDto.Phone
            };
            return await _donorRepository.UpdateDonor(donor);
        }


    }
}


