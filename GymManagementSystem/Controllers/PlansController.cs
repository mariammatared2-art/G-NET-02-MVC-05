using GymManagementSystem.BLL.services.Interfaces;
using GymManagementSystem.BLL.ViewModels;
using GymManagementSystem.DAL.Data.DbContexts;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.PL.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    #region Plans
    public class PlansController : Controller
    {
        private readonly IPlanService _planService;

        private readonly IGenericRepository<Plan> _planRepo;
        private readonly GymDbContext _dbContext;
        public PlansController(IPlanService planService) =>
            _planService = planService ;


        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct);
            return View(plans);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanByIdAsync(id, ct );
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdatePlanViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _planService.UpdatePlanAsync(id, model, ct);
            if (result)
            {
                TempData["successMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = "Failed to update the plan.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Activate(int id,CancellationToken ct)
            {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["successMessage"] = "Plan activation status toggled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to toggle plan activation status.";
            }
            return RedirectToAction(nameof(Index));
        }
       

    }
    #endregion
}
