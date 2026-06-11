using System.Threading.Tasks;
using GymManagment.DAL.Reposiitories.interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymManagment.DAL.Context;
namespace MVC_01.Controllers

{
    public class PlanController : Controller
    { 
        /*private readonly GymDbContext _context;*/
        private readonly IPlanrepository planrepository;

        public PlanController(IPlanrepository planrepository)
        {
           this.planrepository = planrepository;   
        }
        public async Task<IActionResult> Index(CancellationToken _ct)
        {
            var plans = await planrepository.GetallAsync(ct:_ct);
            return View(plans);
        }

        public async Task<IActionResult> Details (int id, CancellationToken ct )
        {
            var plan = await planrepository.GetByIdAsync(id, ct);
            if (plan == null)
                return RedirectToAction(nameof(Index));

            return View(plan);
                
        }
    }
}
