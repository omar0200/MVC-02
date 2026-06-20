using GymManagment.Bll.ViewModels.MemberViewModels;
using GymManagment.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.Bll.Services.Interfaces
{
    public interface ImemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct);
        Task<bool> CreateMemberAsync(CreateMemberView member, CancellationToken ct);
    }
}
