using MVC_01.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Models
{
    public class Member:GymUser
    {
        //joindate == createdat of base entitiy
        public string? photo {  get; set; }

        #region RelationShips

        public HealthRecord HealthRecord { get; set; } = default!;

        public ICollection<MemberShip> plans{ get; set; }
        public ICollection<Session> session{ get; set; }

        #endregion
    }
}
