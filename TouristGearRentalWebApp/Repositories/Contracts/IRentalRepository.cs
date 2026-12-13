using TouristGearRentalWebApp.Models;

namespace TouristGearRentalWebApp.Repositories.Contracts;

public interface IRentalRepository : IGenericRepository<Rental, int>
{
    public Task<IEnumerable<Rental>> GetActiveByCustomerIdAsync(int customerId);
    public Task<int> GetActiveCountByCustomerIdAsync(int customerId);
}
