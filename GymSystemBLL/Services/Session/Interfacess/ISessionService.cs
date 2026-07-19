using GymSystemBLL.Comend;
using GymSystemBLL.ViewModel.SessionViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GymSystemBLL.Services.Session.Interfacess
{
    public interface ISessionService
    {
        public Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct);
        Task<Result> CreateSessionAsync(CreateSessionViewModel Model,CancellationToken ct= default);

        Task<IEnumerable<TrainerSelectViewModel>> GetTrinarForDropDownAsync();
        Task<IEnumerable<CategorySelectViewModel>> GetCategouryForDropDownAsync();
        Task<SessionViewModel> GetSessionByIdAsync(int sessionid,CancellationToken ct = default );
        Task<UpdateSessionViewModel> UpdateSessionAsync(int sessionid,CancellationToken ct= default);
        Task<Result> UpdateSessionAsync(int id , UpdateSessionViewModel model,CancellationToken ct);

        Task<Result> RemoveSessionAsync(int id, CancellationToken ct= default); 
    }
}
