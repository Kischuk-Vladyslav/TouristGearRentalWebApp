using TouristGearRentalWebApp.Models;

namespace TouristGearRentalWebApp.Repositories.Contracts
{
    public interface IGearItemRepository : IGenericRepository<GearItem, int>
    {
        public Task<IEnumerable<GearItem>> GetAllByCategoryIdAsync(int categoryId, string search);
    }
}
