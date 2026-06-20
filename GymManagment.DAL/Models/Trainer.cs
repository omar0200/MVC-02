using GymManagment.DAL.Models.Eums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Models
{
    public class Trainer:GymUser
    {

    //Hire date == createdat  of base class
    public Speciallity Speciallity { get; set; }

        public ICollection<Session> sessions { get; set; }
    }
}
