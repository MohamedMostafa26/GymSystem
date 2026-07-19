using GymSystemBLL.ViewModel.MemberViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemBLL.Services.Member.Interface
{
    public interface IMemberServices
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct=default);
        Task<MemberViewModel?> GetMemberDetailsAsync(int memberid, CancellationToken ct = default);

        Task<MemberToUpdateViewMode> GetMemberToUpdateAsync(int memberid, CancellationToken ct = default);
        Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int memberid, CancellationToken ct = default);

        Task<bool> CreateMemberAsync(CreateMemberViewModel memberViewModel,CancellationToken ct=default);
        Task<bool> UpdateMemberDelailsAsync(int id, MemberToUpdateViewMode member, CancellationToken ct = default);

        Task<bool> DeleteMemberAsync(int memberid, CancellationToken ct = default);



    }
}
