using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.DAL.Repositories
{
    /// <summary>
    /// Generic repository pattern for data access
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    public class Repository<T> where T : class
    {
        protected readonly HealthDietDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(HealthDietDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual IEnumerable<T> GetAll()
        {
            return _dbSet.ToList();
        }

        public virtual T GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public virtual void Add(T entity)
        {
            _dbSet.Add(entity);
        }

        public virtual void Update(T entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
        }

        public virtual void Delete(int id)
        {
            T entity = _dbSet.Find(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
            }
        }

        public virtual void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public virtual int SaveChanges()
        {
            return _context.SaveChanges();
        }

        public virtual IQueryable<T> Query()
        {
            return _dbSet.AsQueryable();
        }
    }
}
