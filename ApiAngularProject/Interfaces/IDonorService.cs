using ApiAngularProject.DTO;
using ApiAngularProject.Models;

namespace ApiAngularProject.Interfaces
{
    public interface IDonorService
    {
        Task<Donor> CreateDonor(DonorDto.CraeteDonorsDto donorDto);
        Task<bool> DeleteDonorAsync(int id);
        Task<IEnumerable<Donor>> FilterDonorsAsync(string? name = null, string? email = null, string? giftName = null);
        Task<IEnumerable<Donor>> GetAllDonors();
        Task<Donor?> UpdateDonor(DonorDto.UpdateDonorDto donorDto);
    }
}