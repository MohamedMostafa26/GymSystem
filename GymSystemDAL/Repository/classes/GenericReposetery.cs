using GymSystemDAL.Context;
using GymSystemDAL.Models.Entites;
using GymSystemDAL.Repository.Interfacess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Repository.classes
{
    public class GenericReposetery<T> : IGenericReposetery<T> where T : BaseEntity , new()
    {
        private readonly GymdbContext _dbcontext;

        public GenericReposetery(GymdbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public void Added(T item)
        {
            _dbcontext.Set<T>().Add(item);
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> Predicate, CancellationToken ct = default)
        {
            return await _dbcontext.Set<T>().AnyAsync(Predicate, ct);
        }

        public async void Delete(int id)
        {
            var item = await _dbcontext.Set<T>().FirstOrDefaultAsync(p => p.Id == id);
            if (item == null) return;
            _dbcontext.Set<T>().Remove(item);
        }
        

        public async Task<T?> FirstOrDefultAsync(Expression<Func<T, bool>> Predicate, CancellationToken ct = default)
        {
            return await _dbcontext.Set<T>().FirstOrDefaultAsync(Predicate, ct);    
        }

        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct)
        {
            return await _dbcontext.Set<T>().ToListAsync(ct) ;
        }

        public async Task<T?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _dbcontext.Set<T>().FirstOrDefaultAsync(p=>p.Id==id);
        }

        public async Task<int> SavedAsync(CancellationToken ct)
        {
           return await _dbcontext.SaveChangesAsync(ct) ;
        }

        public void Update(T item)
        {
            _dbcontext.Set<T>().Update(item);
        }

     
    }
}
