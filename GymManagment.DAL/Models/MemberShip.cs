using MVC_01.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Models
{
    public class MemberShip:BaseClass
    {
        public Member Member{ get; set; }
        public int MemberID{ get; set; }
        public Plan Plan{ get; set; }
        public int PlanID{ get; set; }

        //startDate= created at
        public DateTime EndDate { get; set; }

        public string status => EndDate > DateTime.Now ? "Active" : "Expired";
        public bool isActive => EndDate > DateTime.Now;
    }
}
