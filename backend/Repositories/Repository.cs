using Microsoft.EntityFrameworkCore;
using HotelBooking.Api.Data;
using System.Linq.Expressions;

namespace HotelBooking.Api.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly HotelDbContext _context;
    protected readonly DbSet<T> _dbSet;
    public Repository(HotelDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
    public async Task<T?> GetAsync(int id) => await  _dbSet.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
    public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();
    public void Remove(T entity) => _dbSet.Remove(entity);
    public void Update(T entity) => _dbSet.Update(entity);
    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) => await _dbSet.Where(predicate).ToListAsync();
}
