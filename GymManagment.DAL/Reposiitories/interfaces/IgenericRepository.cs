using GymManagment.DAL.Models;
using MVC_01.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Reposiitories.interfaces
{
    public interface IgenericRepository<Tentity> where Tentity : BaseClass , new()
    {
        //getall
        Task<IEnumerable<Tentity>> GetallAsync(bool tracking = false, CancellationToken ct = default);
        //get by id
        Task<Tentity?> GetByIdAsync(int id, CancellationToken ct = default);
        //add
        Task<int> AddAsync(Tentity  entity, CancellationToken ct = default);
        //update
        Task<int> UpdateAsync(Tentity entity, CancellationToken ct = default);
        //delete
        Task<int> DeleteAsync(Tentity entity, CancellationToken ct = default);
        Task<bool> Anysync(Expression <Func<Tentity , bool >>predicate , CancellationToken ct);  
    }
}
