using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Models
{
    public class Session:BaseClass
    {
        public int capicty {  get; set; }
        public string Description {  get; set; }
        public DateTime startdate{  get; set; }
        public DateTime enddate{  get; set; }


    }
}
