using TouristGearRentalWebApp.Data;
using TouristGearRentalWebApp.Models;
using TouristGearRentalWebApp.Repositories.Contracts;

namespace TouristGearRentalWebApp.Repositories;

public class CustomerRepository : GenericRepository<Customer, int>, ICustomerRepository
{
    private readonly AppDbContext _context;
    public CustomerRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<IEnumerable<Customer>> GetAllAsync() => await base.GetAllAsync();

    public override async Task<Customer?> GetByIdAsync(int id) => await base.GetByIdAsync(id);

    public override async Task AddAsync(Customer entity) => await base.AddAsync(entity);

    public override async Task UpdateAsync(Customer entity) => await base.UpdateAsync(entity);

    public override async Task DeleteAsync(int id) => await base.DeleteAsync(id);

    public override async Task SaveChangesAsync() => await base.SaveChangesAsync();
}
