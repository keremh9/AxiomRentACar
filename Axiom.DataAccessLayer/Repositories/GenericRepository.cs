using Axiom.DataAccessLayer.Abstract;
using Axiom.DataAccessLayer.Concrete;
using System.Collections.Generic;
using System.Linq;

namespace Axiom.DataAccessLayer.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        Context c = new Context(); // Bağlantı nesnemiz

        public void Insert(T entity) { c.Set<T>().Add(entity); c.SaveChanges(); }
        public void Delete(T entity) { c.Set<T>().Remove(entity); c.SaveChanges(); }
        public void Update(T entity) { c.Set<T>().Update(entity); c.SaveChanges(); }
        public List<T> GetList() { return c.Set<T>().ToList(); }
        public T GetById(int id) { return c.Set<T>().Find(id); }
    }
}