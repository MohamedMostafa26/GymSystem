using GymSystemDAL.Models.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Repository.Interfacess
{
    public interface ISessionReposetery : IGenericReposetery<Session>
    {
        Task<IEnumerable<Session>> GetAllSessionsWithTrainerAndCategoryAsync(CancellationToken ct);
        Task<Session?> GetSessionsByIdWithTrainerAndCategoryAsync(int SessionId,CancellationToken ct);
        Task<int> GetCountOfBookedSlotAsync(int SessionId, CancellationToken ct);

    }
}
