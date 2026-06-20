using GymManagment.Bll.Services.Interfaces;
using GymManagment.Bll.ViewModels.MemberViewModels;
using GymManagment.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymManagment.PL.Controllers
{
    public class MembersController : Controller
    {
        //member service
        private readonly ImemberService _memberService;
        public MembersController(ImemberService memberservice)
        {
            _memberService = memberservice;

        }


        //Get :: baseurl/ members/index -->listall members

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllAsync(ct);

            return View(members);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateMember(CreateMemberView member, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => new
                    {
                        Field = x.Key,
                        Error = x.Value.Errors[0].ErrorMessage
                    });

                foreach (var e in errors)
                    Console.WriteLine($"{e.Field}: {e.Error}");

                return View(nameof(Create), member);
            }

            var result = await _memberService.CreateMemberAsync(member, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member created successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to create member.";
            }
                return RedirectToAction(nameof(Index));
        }
    }
}
