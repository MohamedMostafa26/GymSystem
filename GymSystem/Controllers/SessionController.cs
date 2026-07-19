using GymSystemBLL.Services.Session.Interfacess;
using GymSystemBLL.ViewModel.SessionViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace GymSystemPL.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService sessionService;

        public SessionController(ISessionService sessionService)
        {
            this.sessionService = sessionService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var session = await sessionService.GetAllSessionAsync(ct);
            return View(session);
        }
        [HttpGet]
        public async Task<IActionResult> Create( CancellationToken ct)
        {
            await PopulateDropDownAsync();
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> CreatSession(CreateSessionViewModel model,CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownAsync();
                return View(model);
            }
            var result = await sessionService.CreateSessionAsync(model);
            if (result.success)
            {
                TempData["SucsessMassage"] = "Session Created Sucsessfuly";
                 return RedirectToAction("Index");

            }
            TempData["ErrorMassage"] = "Session Failed To Create";
            await PopulateDropDownAsync();
    
            return View(model);
        }

        private async Task PopulateDropDownAsync()
        {
            //Value is Id Text Name
            ViewBag.Trainers = new SelectList( await sessionService.GetTrinarForDropDownAsync(),"Id","Name");
            ViewBag.Categories = new SelectList(await sessionService.GetCategouryForDropDownAsync(), "Id", "Name");
        }


        public async Task<IActionResult> Details(int id , CancellationToken ct)
        {
            var session = await sessionService.GetSessionByIdAsync(id,ct);
            if (session == null)
            {
                TempData["ErrorMessage"] = "session not foun";
                RedirectToAction(nameof(Index));

            }
            return View(session);


        }


        [HttpGet]

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var session = await sessionService.UpdateSessionAsync(id,ct);

            if (session is null) 
            { 
                TempData["ErrorMessage"] = "session can not be edit";
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropDownAsync();
            return View(session);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownAsync();
                return View(model);
            }
            var result = await sessionService.UpdateSessionAsync(id, model, ct);

            if (result.success)
            {
                TempData["SuccessMessage"] = "session updated successfuly";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = result.message;
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
          var session = await sessionService.GetSessionByIdAsync(id);
            if (session is null)
            {
                TempData["ErrorMessage"] = "session  not found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await sessionService.RemoveSessionAsync(id);

            TempData[result.success ? "SucssessMessage" :"ErrorMessage"] = result.success ? "Session Deleted Sucssefult" : result.message; 
            return RedirectToAction(nameof(Index));
        }

    }
}
