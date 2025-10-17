using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Demo_DAL.Models.Shared;

namespace Demo_DAL.Data.Repositories.Interfaces
{
    public interface IGeneric_Repository<TEntity> where TEntity : BaseEntity
    {
        int Add(TEntity entity);
        IEnumerable<TEntity> GetAll(bool withtracking = false);
        IEnumerable<TResult>GetAll<TResult>(Expression <Func<TEntity,TResult>> Selector);
        TEntity? GetById(int id);
        int Remove(TEntity entity);
        int Update(TEntity entity);
        //IEnumerable<TEntity> GetALLIEnumerable();
        //IQueryable<TEntity> GetALLIQueryable();

    }
}
