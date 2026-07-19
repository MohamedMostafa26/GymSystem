using GymSystemDAL.Models.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Repository.Interfacess
{
    public interface IGenericReposetery<T> where T : BaseEntity , new()
    {
        Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);
        Task<T?> GetByIdAsync(int id, CancellationToken ct= default);
        void Update(T item);
        void Delete(int id);
        void Added(T item);

        Task<int> SavedAsync(CancellationToken ct= default);
        
        Task<T?> FirstOrDefultAsync(Expression<Func<T,bool>> Predicate,CancellationToken ct= default);
        Task<bool> AnyAsync(Expression<Func<T,bool>> Predicate,CancellationToken ct= default);





    }
}
