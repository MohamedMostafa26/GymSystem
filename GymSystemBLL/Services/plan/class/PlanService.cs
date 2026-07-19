using GymSystemBLL.Services.plan.intefaces;
using GymSystemDAL.Models.Entites;
using GymSystemDAL.Repository.Interfacess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemBLL.Services.plan
{
    public class PlanService : IplanServices
    {
        private readonly IGenericReposetery<Plan> _planRepo;

        public PlanService(IGenericReposetery<Plan> PlanRepo)
        {
            _planRepo = PlanRepo;
        }
        public async Task<IEnumerable<Plan>> GetAllPlanAsync()
        {
            return await _planRepo.GetAllAsync();
        }

        public Task<Plan?> GetPlanByIdAsync(int id)
        {
            return _planRepo.GetByIdAsync(id);
        }
    }
}
