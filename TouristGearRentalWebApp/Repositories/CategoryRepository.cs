using TouristGearRentalWebApp.Data;
using TouristGearRentalWebApp.Models;
using TouristGearRentalWebApp.Repositories.Contracts;

namespace TouristGearRentalWebApp.Repositories;

public class CategoryRepository : GenericRepository<Category, int>, ICategoryRepository
{
    private readonly AppDbContext _context;
    public CategoryRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<IEnumerable<Category>> GetAllAsync() => await base.GetAllAsync();

    public override async Task<Category?> GetByIdAsync(int id) => await base.GetByIdAsync(id);

    public override async Task AddAsync(Category entity) => await base.AddAsync(entity);

    public override async Task UpdateAsync(Category entity) => await base.UpdateAsync(entity);

    public override async Task DeleteAsync(int id) => await base.DeleteAsync(id);

    public override async Task SaveChangesAsync() => await base.SaveChangesAsync();
}
