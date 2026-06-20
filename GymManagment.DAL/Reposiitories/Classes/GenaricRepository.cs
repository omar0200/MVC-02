using GymManagment.DAL.Context;
using GymManagment.DAL.Models;
using GymManagment.DAL.Reposiitories.interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Reposiitories.Classes
{
    public class GenaricRepository<Tentity> : IgenericRepository<Tentity> where Tentity : BaseClass , new()
    {

        private readonly GymDbContext _dbContext;

        public GenaricRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(Tentity entity, CancellationToken ct = default)
        {
           _dbContext.Set<Tentity>().Add(entity);
            return await _dbContext.SaveChangesAsync();
        }

        public Task<bool> Anysync(Expression<Func<Tentity, bool>> predicate, CancellationToken ct)
        {
            return  _dbContext.Set<Tentity>().AsNoTracking().AnyAsync(predicate, ct);

        }

        public async Task<int> DeleteAsync(Tentity entity, CancellationToken ct = default)
        {
            _dbContext.Set<Tentity>().Remove(entity);
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Tentity>> GetallAsync(bool tracking = false, CancellationToken ct = default)
        {
            if (tracking)
                return await _dbContext.Set<Tentity>().ToListAsync();
            else 
                return await _dbContext.Set<Tentity>().AsNoTracking().ToListAsync();
        }

        public async Task<Tentity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Set<Tentity>().FindAsync(id, ct);

        }

        public async Task<int> UpdateAsync(Tentity entity, CancellationToken ct = default)
        {
             _dbContext.Set<Tentity>().Update(entity);
            return await _dbContext.SaveChangesAsync();

        }
    }
}
