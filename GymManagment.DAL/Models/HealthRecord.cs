 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Models
{
    public class HealthRecord : BaseClass
    {
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public string bloodtype{ get; set; }
        public string? Note{ get; set; }

        //last updated == updatedat base class

        #region RELATIONSHIPS
        public Member Member { get; set; } = default!;

        public int MemberId { get; set; }
        #endregion
    }
}
