using GymManagementSystem.Services.Classes;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.MemberShips;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _memberShipService.GetAllMemberShipAsync(ct);

            return View(memberships);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            await PopulateDropDownAsync(ct);
            return View(new CreateMembershipViewModel { MemberId = memberId ?? 0, StartDate = DateTime.Today });
        }
        private async Task PopulateDropDownAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _memberShipService.GetPlansForDropDownAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _memberShipService.GetMembersForDropDownAsync(ct), "Id", "Name");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownAsync(ct);
                return View(model);
            }
            var result = await _memberShipService.CreateMemberShipAsync(model, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership Created Successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Can not Create this membership");
                await PopulateDropDownAsync(ct);
                return View(model);
            }
            

        }
        [HttpPost]
        public async Task<IActionResult>Cancel(int memberId , CancellationToken ct )
        {
            var result = await _memberShipService.CancelMemberShipAsync(memberId, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Membership cancelled.";
            }
            else
            {
                TempData["ErrorMessage"] = "Can not Cancel this membership.";
            }


            return RedirectToAction(nameof(Index));
        }

    }
    }

