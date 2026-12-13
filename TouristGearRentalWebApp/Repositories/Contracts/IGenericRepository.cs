namespace TouristGearRentalWebApp.Repositories.Contracts
{
    public interface IGenericRepository<TItem, TKey> where TItem : class where TKey : IEquatable<TKey>
    {
        public Task<IEnumerable<TItem>> GetAllAsync();
        public Task<TItem?> GetByIdAsync(TKey id);
        public Task AddAsync(TItem entity);
        public Task UpdateAsync(TItem entity);
        public Task DeleteAsync(TKey id);
        public Task SaveChangesAsync();
    }
}
