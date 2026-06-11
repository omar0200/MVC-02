using MVC_01.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Reposiitories.interfaces
{
    public interface IPlanrepository
    {
        //getall
        Task<IEnumerable<Plan>> GetallAsync(bool tracking = false , CancellationToken ct = default);
        //get by id
        Task<Plan?>GetByIdAsync(int id,CancellationToken ct =default);
        //add
        Task<int> AddAsync(Plan plan, CancellationToken ct = default);
        //update
        Task<int>UpdateAsync(Plan plan, CancellationToken ct = default);
        //delete
        Task<int> DeleteAsync(Plan plan, CancellationToken ct = default);

    }
}
