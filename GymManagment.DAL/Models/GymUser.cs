using GymManagment.DAL.Models.Eums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Models
{
    public abstract class GymUser:BaseClass
    {
        public string Name{ get; set; }
        public string Email{ get; set; }
        public string Phone{ get; set; }
        public DateTime DateOfbirth{ get; set; }
        public Gender gender { get; set; }
        public address address { get; set; }

    }
        [Owned]
        public class address
        {
            public int buildingNo { get; set; } = default!;
            public string street { get; set; } = default!;
            public string city { get; set; } = default!;
        }
}
