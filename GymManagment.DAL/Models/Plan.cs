using GymManagment.DAL.Models;

namespace MVC_01.Models
{
    public class Plan:BaseClass
    {
    
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }   // soft-delete flag

        public ICollection<MemberShip> members{ get; set; }
    }
}

