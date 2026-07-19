using GymSystemBLL.Services.Member.Interface;
using GymSystemBLL.ViewModel.MemberViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GymSystemPL.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberServices memberServis;

        public MemberController(IMemberServices MemberServis)
        {
            memberServis = MemberServis;
        }


        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var tempresulte = TempData["Resulte"];
            var result = await memberServis.GetAllMemberAsync(ct);

            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateMember(CreateMemberViewModel model,CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(nameof(Create), model);
           var resulte= await memberServis.CreateMemberAsync(model, ct);
            if(resulte)
            TempData["Success"]="Member Created Successfuly";
            else
                TempData["Failed"] = "Failed To Created ";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> MemberDetails(int id , CancellationToken ct)
        {
            var memeber = await memberServis.GetMemberDetailsAsync(id, ct);
            if(memeber is null)
            {
                TempData["ErrorMessage"] = "Membre not found";
                return RedirectToAction(nameof(Index));
            }
            return View(memeber);
        }

        [HttpGet]
        public async Task<IActionResult> HealthRecordDetails(int id, CancellationToken ct)
        {
            var HealthRecord = await memberServis.GetMemberHealthRecordAsync(id, ct);
            if (HealthRecord is null)
            {
                TempData["ErrorMessage"] = "HealthRecord not found";
                return RedirectToAction(nameof(Index));
            }
            return View(HealthRecord);
        }
    }
}
