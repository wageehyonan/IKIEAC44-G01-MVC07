using IKIEA.DAL.Contexts;
using IKIEA.DAL.Models.Employees;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKIEA.DAL.Reposatories.GenericRepo
{
    public class GenericReposatory<TEntity> : IGenericReposatory<TEntity> where TEntity : BaseEntity
    {
        private readonly ApplicationDbContext _context;

        public GenericReposatory(ApplicationDbContext context)
        {
            
            this._context = context;
        }

        public IEnumerable<TEntity> GetAll(bool withtracking = false)
        {
            if (withtracking)
            {
                return _context.Set<TEntity>();
            }
            else { return _context.Set<TEntity>().AsNoTracking(); }

        }

        public TEntity GetByID(int id)
        {
            var result = _context.Set<TEntity>().Find(id);
            return result;
        }


        public void Add(TEntity entity)
        {
            _context.Set<TEntity>().Add(entity);
           // return _context.SaveChanges();
        }


        public void Update(TEntity entity)
        {
            _context.Set<TEntity>().Update(entity);
          //  return _context.SaveChanges();
        }


        public void Delete(int id)
        {

            var resultDEL = _context.Set<TEntity>().Find(id);
            _context.Set<TEntity>().Remove(resultDEL);

           // return _context.SaveChanges();

        }

    }
}
