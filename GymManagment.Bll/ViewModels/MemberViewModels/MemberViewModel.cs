using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.Bll.ViewModels.MemberViewModels
{
    public class MemberViewModel
    {
        public int Id { get; set; }
         public string Name { get; set; }
         public string? photo{ get; set; }
         public string gender{ get; set; }
         public string Email{ get; set; }
         public string Phone{ get; set; }

    }
}
