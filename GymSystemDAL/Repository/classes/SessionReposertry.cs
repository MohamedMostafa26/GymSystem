using GymSystemDAL.Context;
using GymSystemDAL.Models.Entites;
using GymSystemDAL.Repository.Interfacess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Repository.classes
{
    public class SessionReposertry : GenericReposetery<Session>, ISessionReposetery
    {
        private readonly GymdbContext dbcontext;

        public SessionReposertry(GymdbContext dbcontext):base(dbcontext) 
        {
            this.dbcontext = dbcontext;
        }
        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAndCategoryAsync(CancellationToken ct)
        {
            var Session =  dbcontext.Set<Session>().AsNoTracking().Include(s=>s.Trainer).Include(s=>s.Category);
            return await Session.ToListAsync(ct);
        }

     

        public async Task<int> GetCountOfBookedSlotAsync(int SessionId, CancellationToken ct) 
        {
            return await dbcontext.Set<Booking>().AsNoTracking().CountAsync(s => s.Id == SessionId);
        }

        public async Task<Session?> GetSessionsByIdWithTrainerAndCategoryAsync(int SessionId, CancellationToken ct)
        {
            var Session =  dbcontext.Set<Session>().Include(s => s.Trainer).Include(s => s.Category).FirstOrDefaultAsync(s=>s.Id == SessionId);
            return await Session;

        }
    }
}
