using IKIEA.DAL.Models.Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKIEA.DAL.Reposatories.GenericRepo
{
    public interface IGenericReposatory<TEntity> where TEntity : BaseEntity
    {
        public IEnumerable<TEntity> GetAll(bool withtracking = false);

        public TEntity GetByID(int id);


        public void Add(TEntity entity);



        public void Update(TEntity entity);



        public void Delete(int id);

    }
}
