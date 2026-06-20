using GymManagment.DAL.Reposiitories.interfaces;
using Microsoft.AspNetCore.Mvc;
using MVC_01.Models;
namespace MVC_01.Controllers

{
    public class PlanController : Controller
    {
        /*private readonly GymDbContext _context;*/
        private readonly IgenericRepository<Plan> _planrepository;

        public PlanController(IgenericRepository<Plan> planrepository)
        {
            _planrepository = planrepository;
        }
        public async Task<IActionResult> Index(CancellationToken _ct)
        {
            var plans = await _planrepository.GetallAsync(ct: _ct);
            return View(plans);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var plan = await _planrepository.GetByIdAsync(id, ct);
            if (plan == null)
                return RedirectToAction(nameof(Index));

            return View(plan);

        }
    }
}
