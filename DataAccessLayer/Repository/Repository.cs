using Car.Model.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repository;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly CarShowRoomDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(CarShowRoomDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }


    public async Task<IEnumerable<T>> GetAlLAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<T> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
        _context.SaveChangesAsync();
    }

    public void Remove(T entity)
    {
        _dbSet.Remove(entity);
        _context.SaveChangesAsync();
    }
}