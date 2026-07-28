using GymManagementSystem.BLL.services.Interfaces;
using GymManagementSystem.BLL.ViewModels.TranierViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using GymManagementSystem.PL.Controllers;


namespace GymManagementSystem.PL.Controllers
{
    public class TrainersController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainersController(ITrainerService trainerService)
        {
           _trainerService = trainerService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            return View(await _trainerService.GetAllTrainersAsync(ct));
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        public ITrainerService Get_trainerService()
        {
            return _trainerService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, ITrainerService _trainerService, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);
            var result = await _trainerService.CreateTrainerAsync(model, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to create trainer. Email or phone may already exist.";
                ModelState.AddModelError(string.Empty, "Failed to create trainer. Email or phone may already exist.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Trainer created successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerToUpdateAsync(id, ct);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, TrainerToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);
            var result = await _trainerService.UpdateTrainerDetailsAsync(id, model, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to update trainer. Email or phone may already exist.";
                ModelState.AddModelError(string.Empty, "Failed to update trainer. Email or phone may already exist.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Trainer updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await _trainerService.GetTrainerAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to delete trainer. They may have future sessions scheduled.";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Trainer deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> DetailConfirmed(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerAsync(id, ct);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        
    }
}
