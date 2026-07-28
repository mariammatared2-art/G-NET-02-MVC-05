using GymManagementSystem.BLL.services.Interfaces;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GymManagementSystem.PL.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;

       public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public IMemberService MemberService { get; }

        // Get BaseUrl/Members/Index
        // Index - List All Members

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }


        // Get BaseUrl/Members/MemberDetails/{Id}
        // MemberDetails - Displays one Member Profile Details
        public async Task<IActionResult> MemberDetails(int id, CancellationToken ct)
        {
           var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
                
            }
            return View(member);

        }
        // Get BaseUrl/Members/HealthRecordDetails/{Id}
        // HealthRecordDetails - Display one Health Record Details
        public async Task<IActionResult> HealthRecordDetails(int id, CancellationToken ct)
        {
            var healthRecord = await _memberService.GetMemberHealthRecordDetailsAsync(id, ct);
            if (healthRecord == null)
            {
                TempData["ErrorMessage"] = "Health record not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(healthRecord);
        }
        #region Create Member
        // Get BaseUrl/Members/Create
        // Create - Displays Create Form
        public IActionResult Create()
        {
            return View();
        }

        // Post BaseUrl/Members/Create Member
        // Create - Submit Crate Form
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model , CancellationToken ct) 
        {

            var result = await _memberService.CreateMemberAsync(model, ct);
            if (!ModelState.IsValid)
            {
                return View(model);
            }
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
        
        #endregion

        #region Edit Member
        // Get BaseUrl/Members/Edit/{Id}
        // Edit - Displays Edit Form
        public async Task<IActionResult> EditMember(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        // Post BaseUrl/Members/Edit Member
        // Edit - Submit Edit Form
        [HttpPost]
        public async Task<IActionResult> EditMember(int id, MemberToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _memberService.UpdateMemberDetailsAsync(id, model, ct);
            if (result== true)
            {
                TempData["SuccessMessage"] = "Member updated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update member.";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete Member
        // Get BaseUrl/Members/Delete/{Id}
        // Delete - Display Delete Form
        public async Task<IActionResult> DeleteMember(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
            
        }
        // Post BaseUrl/Members/DeleteConfirmation/{Id}
        // DeleteConfirmation - Submit Delete Form
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed (int id, CancellationToken ct)
        {
            var member = await _memberService.RemoveMemberAsync(id, ct);
            if (member)
            {
                TempData["SuccessMessage"] = "Member deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete member.";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
