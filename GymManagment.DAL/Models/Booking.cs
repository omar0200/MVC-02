using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Models
{
    public class Booking:BaseClass
    {
        public Member  Member{ get; set; }
        public int Memberid{ get; set; }
        public Session Session { get; set; }
        public int Sessionid { get; set; }

        public bool IsAttended { get; set; }
        public int BookingDays { get; set; }

    }
}
