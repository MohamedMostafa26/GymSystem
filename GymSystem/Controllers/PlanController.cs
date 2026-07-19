using GymSystemBLL.Services.plan.intefaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GymSystemPL.Controllers
{
    public class PlanController : Controller
    {
        private readonly IplanServices plan;

        public PlanController(IplanServices Plan)
        {
            plan = Plan;
        }
        public async Task<IActionResult> Index()
        {
            var result = await plan.GetAllPlanAsync();
            return View(result);
        }

        public async Task<IActionResult> Details(int id)
        {
            var result = await plan.GetPlanByIdAsync(id);
            return View(result);
        }
    }
}
