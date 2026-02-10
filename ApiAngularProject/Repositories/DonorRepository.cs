
using ApiAngularProject.Data;
using ApiAngularProject.Interfaces;
using ApiAngularProject.Models;
using Microsoft.EntityFrameworkCore;



namespace ApiAngularProject.Repositories
{

    public class DonorRepository : IDonorRepository
    {
        private readonly StoreContext _context;

        public DonorRepository(StoreContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Donor>> GetAllDonors()
        {
            return await _context.Donors
            .Include(d => d.Gifts)
            .ThenInclude(g=>g.Category)
            .ToListAsync();
        }
        public async Task<Donor> CreateDonor(Donor donor)
        {
            _context.Donors.Add(donor);
            await _context.SaveChangesAsync();
            return donor;
        }
        public async Task<Donor?> UpdateDonor(Donor donor)
        {

            var existingDonor = await _context.Donors.FindAsync(donor.Id);
            if (existingDonor == null) return null;

            existingDonor.Name = donor.Name;
            existingDonor.Email = donor.Email;
            existingDonor.Phone = donor.Phone;

            await _context.SaveChangesAsync();
            return existingDonor;
        }

        public async Task<bool> DeleteDonorAsync(int id)
        {

            var donor = await _context.Donors.FindAsync(id);
            if (donor == null) return false;
            _context.Donors.Remove(donor);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<Donor>> FilterDonorsAsync(
     string? name = null,
     string? email = null,
     string? giftName = null)
        {
            var query = _context.Donors
                .Include(d => d.Gifts)
                .ThenInclude(g => g.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(d => d.Name.Contains(name));

            if (!string.IsNullOrWhiteSpace(email))
                query = query.Where(d => d.Email.Contains(email));

            if (!string.IsNullOrWhiteSpace(giftName))
                query = query.Where(d => d.Gifts.Any(g => g.Name.Contains(giftName)));

            return await query.ToListAsync();
        }

    }
}