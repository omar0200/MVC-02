using GymManagment.DAL.Models;

namespace GymManagment.Bll.Services.Classes
{
    internal class Address : address
    {
        public int BuildingNumber { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
    }
}