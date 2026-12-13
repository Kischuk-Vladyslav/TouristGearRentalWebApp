using Microsoft.EntityFrameworkCore;
using TouristGearRentalWebApp.Data;
using TouristGearRentalWebApp.Models;
using TouristGearRentalWebApp.Repositories.Contracts;

namespace TouristGearRentalWebApp.Repositories;

public class GearItemRepository : GenericRepository<GearItem, int>, IGearItemRepository
{
    private readonly AppDbContext _context;

    public GearItemRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<IEnumerable<GearItem>> GetAllAsync() => await base.GetAllAsync();

    public async Task<IEnumerable<GearItem>> GetAllByCategoryIdAsync(int categoryId, string search)
    {
        var query = _context.GearItems.Include(g => g.Category).AsQueryable();

        if (categoryId > 0)
            query = query.Where(g => g.CategoryId == categoryId);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(g => g.Name.Contains(search));

        return await query.ToListAsync();
    }

    public override async Task<GearItem?> GetByIdAsync(int id) => await base.GetByIdAsync(id);

    public override async Task AddAsync(GearItem entity) => await base.AddAsync(entity);

    public override async Task UpdateAsync(GearItem entity) => await base.UpdateAsync(entity);

    public override async Task DeleteAsync(int id) => await base.DeleteAsync(id);

    public override async Task SaveChangesAsync() => await base.SaveChangesAsync();
}
