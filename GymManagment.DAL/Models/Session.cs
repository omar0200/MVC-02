using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Models
{
    public class Session:BaseClass
    {
        public int Capacity {  get; set; }
        public string Description {  get; set; }
        public DateTime startdate{  get; set; }
        public DateTime enddate{  get; set; }

        public Trainer Trainer { get; set; }
        public int TrainerID { get; set; }

        public Category Category { get; set; }

        public int CategoryID { get; set; }

        public ICollection<Booking> Member { get; set; }


    }
}
