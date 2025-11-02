using ApiProject.Models;

namespace ApiProject.Repository
{
    public class GenericRepository<TEntity> where TEntity : class
    {
        // Implement generic methods for CRUD operations here
        ITI_newContext db;
        public GenericRepository(ITI_newContext context)
        {
            db = context;
        }
        public List<TEntity> GetAll()
        {
            return db.Set<TEntity>().ToList();
        }
        public TEntity GetById(object id)
        {
            return db.Set<TEntity>().Find(id);
        }
        public void Add(TEntity entity)
        {
            db.Set<TEntity>().Add(entity);
            db.SaveChanges();
        }
        public void Update(TEntity entity)
        {
            db.Set<TEntity>().Update(entity);
            db.SaveChanges();
        }
        public void Delete(object id)
        {
            TEntity entity = db.Set<TEntity>().Find(id);
            if (entity != null)
            {
                db.Set<TEntity>().Remove(entity);
                db.SaveChanges();
            }
        }
    }
}

