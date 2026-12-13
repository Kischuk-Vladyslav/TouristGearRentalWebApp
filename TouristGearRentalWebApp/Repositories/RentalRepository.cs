using Microsoft.EntityFrameworkCore;
using TouristGearRentalWebApp.Data;
using TouristGearRentalWebApp.Enums;
using TouristGearRentalWebApp.Models;
using TouristGearRentalWebApp.Repositories.Contracts;

namespace TouristGearRentalWebApp.Repositories;

public class RentalRepository : GenericRepository<Rental, int>, IRentalRepository
{
    private readonly AppDbContext _context;

    public RentalRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<IEnumerable<Rental>> GetAllAsync() => await base.GetAllAsync();

    public override async Task<Rental?> GetByIdAsync(int id) => await base.GetByIdAsync(id);

    public async Task<IEnumerable<Rental>> GetActiveByCustomerIdAsync(int customerId)
    {
        return await _context.Rentals
            .Include(r => r.GearItem)
            .Where(r => r.CustomerId == customerId && r.Status == RentalStatus.Active)
            .ToListAsync();
    }

    public async Task<int> GetActiveCountByCustomerIdAsync(int customerId)
    {
        return await _context.Rentals
            .CountAsync(r => r.CustomerId == customerId && r.Status == RentalStatus.Active);
    }

    public override async Task AddAsync(Rental entity) => await base.AddAsync(entity);

    public override async Task UpdateAsync(Rental entity) => await base.UpdateAsync(entity);

    public override async Task DeleteAsync(int id) => await base.DeleteAsync(id);

    public override async Task SaveChangesAsync() => await base.SaveChangesAsync();
}
