using GymManagment.DAL.Context;
using GymManagment.DAL.Reposiitories.interfaces;
using Microsoft.EntityFrameworkCore;
using MVC_01.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Reposiitories.Classes
{
    public class PlanReporsitory : IPlanrepository
    {
        //database connection 
        private readonly GymDbContext _db;

        public PlanReporsitory(GymDbContext dbContext)
        {
            _db = dbContext;
        }
        async Task<int> IPlanrepository.AddAsync(Plan plan, CancellationToken ct)
        {
            _db.Plans.Add(plan);
            return await _db.SaveChangesAsync(ct); 
        }

        async Task<int> IPlanrepository.DeleteAsync(Plan plan, CancellationToken ct)
        {
            _db.Plans.Remove(plan);
            return await _db.SaveChangesAsync(ct);
        }

        async Task<IEnumerable<Plan>> IPlanrepository.GetallAsync(bool tracking =false, CancellationToken ct =default)
        {
            if (tracking)
                return await _db.Plans.ToListAsync(ct);
            else
                return await _db.Plans.AsNoTracking().ToListAsync(ct);
        }

        async Task<Plan?> IPlanrepository.GetByIdAsync(int id, CancellationToken ct)
        {
            return await _db.Plans.FindAsync(id, ct);
        }

        async Task<int> IPlanrepository.UpdateAsync(Plan plan, CancellationToken ct)
        {
            _db.Plans.Update(plan);
            return await    _db.SaveChangesAsync(ct);
        }
    }
}
