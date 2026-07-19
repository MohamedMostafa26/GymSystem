using GymSystemDAL.Models.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemBLL.Services.plan.intefaces
{
    public interface IplanServices
    {
        Task<IEnumerable<Plan>> GetAllPlanAsync();
        Task<Plan?> GetPlanByIdAsync(int id);

    }
}
