using GymSystemDAL.Models.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Repository.Interfacess
{
    public interface IUnitOfWork
    {
        public IGenericReposetery<T> GetRepo<T>() where T : BaseEntity, new() ;
        Task<int> CompletAsync();
        public ISessionReposetery SessionRepo {  get; }
    }
}
