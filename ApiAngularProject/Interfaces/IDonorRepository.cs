using ApiAngularProject.Models;

namespace ApiAngularProject.Interfaces
{
    public interface IDonorRepository
    {
        Task<Donor> CreateDonor(Donor donor);
        Task<bool> DeleteDonorAsync(int id);
        Task<IEnumerable<Donor>> FilterDonorsAsync(string? name = null, string? email = null, string? giftName = null);
        Task<IEnumerable<Donor>> GetAllDonors();
        Task<Donor?> UpdateDonor(Donor donor);
        
        
        
    }
}