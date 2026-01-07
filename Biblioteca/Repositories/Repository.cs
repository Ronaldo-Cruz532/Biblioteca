using Biblioteca.Models.Entities;

namespace Biblioteca.Repositories
{
    public class Repository<T> where T : class
    {
        private readonly BibliotecaContext context;

        public Repository(BibliotecaContext context)
        {
            this.context = context;
        }
        public virtual T? Get(object id)
        {
            return context.Find<T>(id);
        }

        public virtual IEnumerable<T> GetAll()
        {
            return context.Set<T>();
        }

        public virtual void Insert(T entity)
        {
            context.Add(entity);
            context.SaveChanges();
        }

        public virtual void Update(T entity)
        {
            context .Update(entity);
            context.SaveChanges();
        }

        public virtual void Delete(object id)
        {
            var entity = context.Find<T>(id);
            if (entity != null)
            {
                context.Remove(entity);
                context.SaveChanges();
            }
        }
        public virtual async Task InsertAsync(T entity)
        {
            await context.AddAsync(entity);
            await context.SaveChangesAsync();
        }
    }
}
