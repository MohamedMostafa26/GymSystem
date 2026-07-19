using GymSystemBLL.Services.Member.Interface;
using GymSystemBLL.ViewModel.MemberViewModels;
using GymSystemDAL.Repository.Interfacess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Models.Entites
{
    public class MemberServices : IMemberServices
    {
        private readonly IUnitOfWork unitOfWork;

        public MemberServices(IUnitOfWork UnitOfWork)
        {
            unitOfWork = UnitOfWork;
        }

        public async Task<bool> UpdateMemberDelailsAsync(int id, MemberToUpdateViewMode member, CancellationToken ct = default)
        {
            var _member = await unitOfWork.GetRepo<Member>().GetByIdAsync(id, ct);
            if (_member == null) return false;
            if (await unitOfWork.GetRepo<Member>().AnyAsync(m => m.Email == member.Email && m.Id != id)) return false;
            if (await unitOfWork.GetRepo<Member>().AnyAsync(m => m.Phone == member.Phone && m.Id != id)) return false;

            _member.Email = member.Email;
            _member.Phone = member.Phone;
            _member.Address.City = member.City;
            _member.Address.BuldingNumber = member.BuildingNumber;
            _member.Address.Street = member.Street;
            _member.UpdateAt = DateTime.Now;

            unitOfWork.GetRepo<Member>().Update(_member);
            var result = await unitOfWork.CompletAsync();
            return result > 0;



        }
        public async Task<bool> CreateMemberAsync(CreateMemberViewModel memberViewModel, CancellationToken ct = default)
        {
            var emailexsist = await unitOfWork.GetRepo<Member>().AnyAsync(m => m.Email == memberViewModel.Email);
            var phoneexsist = await unitOfWork.GetRepo<Member>().AnyAsync(m => m.Phone == memberViewModel.Phone);
            if (emailexsist && phoneexsist) return false;

            var member = new Member()
            {
                Email = memberViewModel.Email,
                Phone = memberViewModel.Phone,
                Name = memberViewModel.Name,
                DateOfBrith = memberViewModel.DateOfBirth,
                Gender = memberViewModel.Gender,
                Address = new Address()
                {
                    City = memberViewModel.City,
                    BuldingNumber = memberViewModel.BuildingNumber,
                    Street = memberViewModel.Street,
                },
                HealthRecord = new HealthRecord()
                {
                    Wight = memberViewModel.HealthRecordViewModel.Height,
                    Hight = memberViewModel.HealthRecordViewModel.Height,
                    BllodType = memberViewModel.HealthRecordViewModel.BloodType,
                    Note = memberViewModel.HealthRecordViewModel.Note,

                }

            };
            unitOfWork.GetRepo<Member>().Added(member);
            var result = await unitOfWork.CompletAsync();
            return result > 0;
        }

        public async Task<bool> DeleteMemberAsync(int memberid, CancellationToken ct = default)
        {

            var HasFutureSession = await unitOfWork.GetRepo<Booking>().AnyAsync(b => b.MemberId == memberid && b.Session.EndDate > DateTime.Now);
            if (HasFutureSession) return false;
            unitOfWork.GetRepo<Member>().Delete(memberid);
            var result = await unitOfWork.CompletAsync();
            return result > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var member = await unitOfWork.GetRepo<Member>().GetAllAsync(ct);
            if (!member.Any()) return [];
            var memberviewmodel = member.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Photo = m.Photo,
                Gender = m.Gender.ToString(),


            });
            return memberviewmodel;
        }

        public async Task<MemberViewModel?> GetMemberDetailsAsync(int memberid, CancellationToken ct = default)
        {
            var member = await unitOfWork.GetRepo<Member>().GetByIdAsync(memberid, ct);
            if (member == null) return null;
            var membervm = new MemberViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Photo = member.Photo,
                Gender = member.Gender.ToString(),
                Address = $"{member.Address.BuldingNumber} - {member.Address.Street} - {member.Address.City}"

            };
            var activemembership = await unitOfWork.GetRepo<Membership>().FirstOrDefultAsync(mb => mb.MemberId == memberid && mb.EndDate > DateTime.Now, ct);
            if (activemembership is not null)
            {
                var activeplan = await unitOfWork.GetRepo<Plan>().GetByIdAsync(activemembership.Id, ct);
                membervm.PlanName = activeplan?.Name;
                membervm.MemberShipEndDate = activemembership.CreatedAt.ToShortDateString();
                membervm.MemberShipEndDate = activemembership.EndDate.ToShortDateString();
            }
            return membervm;


        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int memberid, CancellationToken ct = default)
        {
            var recored = await unitOfWork.GetRepo<HealthRecord>().FirstOrDefultAsync(r => r.MemberId == memberid, ct);
            if (recored is null) return null;
            return new HealthRecordViewModel()
            {
                Weight = recored.Wight,
                Height = recored.Hight,
                Note = recored.Note,
                BloodType = recored.BllodType,
            };

        }

        public async Task<MemberToUpdateViewMode> GetMemberToUpdateAsync(int memberid, CancellationToken ct = default)
        {
            var member = await unitOfWork.GetRepo<Member>().GetByIdAsync(memberid, ct);
            if (member == null) return null;

            return new MemberToUpdateViewMode()
            {
                Name = member.Name,
                Phone = member.Phone,
                Photo = member.Photo,
                Email = member.Email,
                Street = member.Address.Street,
                City = member.Address.City,
                BuildingNumber = member.Address.BuldingNumber,

            };
        }

    }
}
