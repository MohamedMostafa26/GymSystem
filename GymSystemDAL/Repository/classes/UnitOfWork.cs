using GymSystemDAL.Context;
using GymSystemDAL.Models.Entites;
using GymSystemDAL.Repository.Interfacess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Repository.classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GymdbContext dbcontext;
        private readonly Dictionary<string, object> _Repos = [];

        public UnitOfWork(GymdbContext dbcontext)
        {
            this.dbcontext = dbcontext;
            SessionRepo = new SessionReposertry(dbcontext);
        }

        public ISessionReposetery SessionRepo { get; }

        public async Task<int> CompletAsync()
        {
            return await dbcontext.SaveChangesAsync();
        }

        public IGenericReposetery<T> GetRepo<T>() where T : BaseEntity, new()
        {
            var TypeName = typeof(T).Name;
            if (_Repos.TryGetValue(TypeName, out object repo))
                return (IGenericReposetery<T>) repo;
            var NewRepo = new GenericReposetery<T>(dbcontext);
            _Repos[TypeName] = NewRepo;
            return NewRepo;
        }
    }
}
