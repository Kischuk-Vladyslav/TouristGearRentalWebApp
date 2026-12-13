using TouristGearRentalWebApp.Data;
using TouristGearRentalWebApp.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace TouristGearRentalWebApp.Repositories;

public class GenericRepository<TItem, TKey> : IGenericRepository<TItem, TKey> where TItem : class where TKey : IEquatable<TKey>
{
    private readonly AppDbContext _context;
    public GenericRepository(AppDbContext context)
    {
        _context = context;
    }
    public virtual async Task<IEnumerable<TItem>> GetAllAsync() => await _context.Set<TItem>().ToListAsync();

    public virtual async Task<TItem?> GetByIdAsync(TKey id) => await _context.Set<TItem>().FindAsync(id);

    public virtual async Task AddAsync(TItem entity) => await _context.Set<TItem>().AddAsync(entity);

    public virtual async Task UpdateAsync(TItem entity) => _context.Set<TItem>().Update(entity);

    public virtual async Task DeleteAsync(TKey id)
    {
        var entity = await _context.Set<TItem>().FindAsync(id);
        if (entity != null)
            _context.Set<TItem>().Remove(entity);
    }

    public virtual async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}
