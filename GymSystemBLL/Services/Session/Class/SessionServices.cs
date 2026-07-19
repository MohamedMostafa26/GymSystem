using AutoMapper;
using GymSystemBLL.Comend;
using GymSystemBLL.Services.Session.Interfacess;
using GymSystemBLL.ViewModel.SessionViewModel;
using GymSystemDAL.Repository.Interfacess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace GymSystemDAL.Models.Entites;



    public class SessionServices : ISessionService
{
        private readonly IUnitOfWork unitOfWork;

        public SessionServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            Mapper = mapper;
        }

        public IMapper Mapper { get; }

    public async Task<Result> CreateSessionAsync(CreateSessionViewModel Model,CancellationToken ct = default)
    {
    
        if (Model.EndDate <= Model.StartDate) return Result.Validation("End Date Must Be After Start Date");
        if (Model.StartDate <= DateTime.Now) return Result.Validation("Star data must be in the future");
        var TrinerRepo = unitOfWork.GetRepo<Trainer>();
        var Triner = await TrinerRepo.GetByIdAsync(Model.TrainerId, ct);

        if (Triner is null ) return Result.NotFound("Trainer Not Found");

        var CategoryRepo = unitOfWork.GetRepo<Category>();
        var Category = await CategoryRepo.GetByIdAsync(Model.TrainerId, ct);

        if (Category is null) return Result.NotFound("Categoury Not Found");

        var session = Mapper.Map<CreateSessionViewModel, Session>(Model);

        var SessionRepo = unitOfWork.GetRepo<Session>();

        SessionRepo.Added(session);
        var result = await unitOfWork.CompletAsync();

        return result > 0 ? Result.Ok() : Result.Fail("Fail to create session");

    }

    public async Task<SessionViewModel> GetSessionByIdAsync(int sessionid, CancellationToken ct = default)
    {
        var result= await unitOfWork.SessionRepo.GetSessionsByIdWithTrainerAndCategoryAsync(sessionid, ct);
        if (result is null) return null;
        var mapsession = Mapper.Map<Session,SessionViewModel>(result);
        mapsession.AvailableSlots = mapsession.Capacity - await unitOfWork.SessionRepo.GetCountOfBookedSlotAsync(mapsession.Id,ct);

        return mapsession;
    }

    public async Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct)
        {
            var Session = await unitOfWork.SessionRepo.GetAllSessionsWithTrainerAndCategoryAsync(ct);
            if (!Session.Any()) return null;
            Session =Session.OrderByDescending(x => x.StartDate);
            //Model To ViewModel
            var MappedSession = Mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(Session);
           

            foreach(var session in MappedSession)
            {
                session.AvailableSlots= session.Capacity- await unitOfWork.SessionRepo.GetCountOfBookedSlotAsync(session.Id, ct);
            }
            return MappedSession;
        }

    public async Task<IEnumerable<CategorySelectViewModel>> GetCategouryForDropDownAsync()
    {
        var Category = await unitOfWork.GetRepo<Category>().GetAllAsync();
        return Mapper.Map<IEnumerable<Category>, IEnumerable<CategorySelectViewModel>>(Category);
    }

    public async Task<IEnumerable<TrainerSelectViewModel>> GetTrinarForDropDownAsync()
    {
        var Trainer = await unitOfWork.GetRepo<Trainer>().GetAllAsync();
        return Mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerSelectViewModel>>(Trainer);

    }

    public async Task<UpdateSessionViewModel> UpdateSessionAsync(int sessionid, CancellationToken ct = default)
    {
        var session = await unitOfWork.GetRepo<Session>().GetByIdAsync(sessionid);
        if (session != null) return null;
        if (!await SessionForUpdateAsync(session, ct)) return null;

        return Mapper.Map<Session, UpdateSessionViewModel>(session);


    }
    private async Task<bool> SessionForUpdateAsync(Session session,CancellationToken ct)
    {
        if (session.StartDate <= DateTime.Now) return false;
        var booked = await unitOfWork.SessionRepo.GetCountOfBookedSlotAsync(session.Id,ct);
        return booked == 0;

    }

    public async Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct)
    {
       var session = await unitOfWork.SessionRepo.GetByIdAsync(id,ct);

        if (session is null) return Result.NotFound("Session not found");

        if (session.StartDate <= DateTime.Now) return Result.Fail("can not a session that has already started ");

        var booked = await unitOfWork.SessionRepo.GetCountOfBookedSlotAsync(session.Id,ct);

        if (booked > 0)
            return Result.Fail("can not edit a session that has booked slots ");

        if (model.EndDate <= model.StartDate) return Result.Validation("edit must be after start date");
        if (model.StartDate <= DateTime.Now) return Result.Validation("Star data must be in the future");
        var TrinerRepo = unitOfWork.GetRepo<Trainer>();
        var Triner = await TrinerRepo.GetByIdAsync(model.TrainerId, ct);

        if (Triner is null) return Result.NotFound("Trainer Not Found");

        session.UpdateAt = DateTime.Now;

        Mapper.Map(model, session);

        unitOfWork.SessionRepo.Update(session);
        return await unitOfWork.CompletAsync() > 0 ? Result.Ok() : Result.Fail("Fail To Create session");



    }

    public async Task<Result> RemoveSessionAsync(int id, CancellationToken ct = default)
    {
        var repo  = unitOfWork.GetRepo<Session>();  

        var session = await repo.GetByIdAsync(id, ct);

        if (session is null) return Result.NotFound("Session not found");
        if (session.EndDate >= DateTime.Now) return Result.Fail("can not a sesstion that has not yet endedd");
        var bookedcount = await unitOfWork.SessionRepo.GetCountOfBookedSlotAsync(id,ct);
        if (bookedcount > 0) return Result.Fail("can not delete a session  that has booked");
        repo.Delete(id);

        return await unitOfWork.CompletAsync() > 0 ? Result.Ok() : Result.Fail("fail to remove session");


    }
}

