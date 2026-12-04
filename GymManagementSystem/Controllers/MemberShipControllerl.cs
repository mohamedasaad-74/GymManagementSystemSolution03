using GymManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberShipControllerl : Controller
    {
        private readonly IMemberShipService memberShipService;

        public MemberShipControllerl(IMemberShipService _memberShipService)
        {
            _memberShipService = memberShipService;
        }
        public IActionResult Index(CancellationToken ct)
        {
            var memberships =await _membershipService.GetAllMemberShipsAsync(ct);
            return View(memberships);
        }
    }
}
