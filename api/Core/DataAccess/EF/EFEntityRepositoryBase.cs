
using Entity;
using Entity.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;


namespace Core.DataAccess.EF
{
    public class EFEntityRepositoryBase<TEntity> : IEntityRepository<TEntity> where TEntity : class, IEntity, new()

    {
        protected readonly DbContext _context;
        public EFEntityRepositoryBase(DbContext context)
        {
            _context = context;
        }
        public void Add(TEntity entity)
        {
            var added = _context.Entry(entity);
            added.State = EntityState.Added;
            _context.SaveChanges();
        }

        public bool Any(Expression<Func<TEntity, bool>> filter)
        {
            return _context.Set<TEntity>().Any(filter);
        }

        public string DataControl(string data)
        {
            
            string[] EskiHarfler = new[] { "ğ", "ç", "ş", "ü", "ö", "ı", "Ğ", "Ç", "Ş", "Ü", "Ö", "İ" ," "};
            string[] YeniHarfler = new[] { "g", "c", "s", "u", "o", "i", "g", "c", "s", "u", "o", "i" ,""};
            string txtMetin = data;
           
            for (int i = 0; i < EskiHarfler.Length; i++)
            {
                txtMetin = txtMetin.Replace(EskiHarfler[i], YeniHarfler[i]);
                
            }
            return txtMetin;
         
        }

      

        public void Delete(TEntity entity)
        {

            var deleted = _context.Entry(entity);
            deleted.State = EntityState.Deleted;
            _context.SaveChanges();

        }

        public IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> filter)
        {
            return _context.Set<TEntity>().Where(filter);
        }

        public TEntity Get(Expression<Func<TEntity, bool>> filter)
        {
            return _context.Set<TEntity>().FirstOrDefault(filter);
        }

        public List<TEntity> GetAll(Expression<Func<TEntity, bool>> filter = null)
        {
            return filter == null ? _context.Set<TEntity>().ToList() : _context.Set<TEntity>().Where(filter).ToList();
        }

        public void Update(TEntity entity)
        {
            var updated = _context.Entry(entity);
            var data = (updated.Entity as BaseEntity);
            if (data!=null)
            {
                data.UpdateDate = DateTime.Now;
                updated.State = EntityState.Modified;
            }
            
            _context.SaveChanges();
        }
    }
}
