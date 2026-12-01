using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositores.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private IPlanService _planService;
       
        public PlanController(IPlanService planService )
        {
          _planService = planService; 
        }
        #region Index& indextest
  
        public IActionResult IndexTest()
        {
            return View();
        }
        public async Task<IActionResult> Index()
        {
            var PlanViewModels=  await _planService.GetAllPlansAsync();


            return View(PlanViewModels);

        }
        #endregion
        #region Edit 
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanToUpdateAsync(id, ct);

            if (plan is null )
            {
                TempData["ErrorMessage"] = "This Plan can't be Edited";
                return RedirectToAction(nameof(Index));
            }
           
            return View(plan);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(UpdatedPlan);
            var plan = await _planService.UpdatePlanAsync(id, UpdatedPlan, ct);
            if (plan)
            {

                TempData["ErrorMessage"] = "This Plan can't be Edited";
                return RedirectToAction(nameof(Index));
            
          

            }
            TempData["SuccessMessage"] = "Plan updated successfully";
            return RedirectToAction(nameof(Index));
        #endregion

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggelStatus(int id, CancellationToken ct)
        {
            var result =await _planService.ToggleActivationAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan status changes ";
            else
                TempData["ErrorMessage"] = "Failed to Change Plan status";
            

            return RedirectToAction(nameof(Index));
            
        }


    }
}


    