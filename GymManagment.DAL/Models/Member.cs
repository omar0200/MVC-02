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
    }
}
