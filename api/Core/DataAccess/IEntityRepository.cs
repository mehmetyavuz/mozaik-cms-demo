
using Entity;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;


namespace Core.DataAccess
{
    public interface IEntityRepository<T> where T:class, IEntity,new()
    {
        public void Add(T entity);
        public void Delete(T entity);
        public void Update(T entity);
        public List<T> GetAll(Expression<Func<T,bool>> filter=null);
        public IEnumerable<T> Find(Expression<Func<T, bool>> filter);
        public T Get(Expression<Func<T,bool>> filter);
        public bool Any(Expression<Func<T, bool>> filter);

        public string DataControl(string data);

    }
}
