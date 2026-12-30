using Hotel_System.Data;
using Hotel_System.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hotel_System.Repos.Implementations
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        private AppDBContext context;
        public GenericRepo(AppDBContext context)
        {
            this.context = context;
        }

        public async Task Add(T item)
        {
            await context.Set<T>().AddAsync(item);
        }

        public async Task Delete(T item)
        {
            context.Set<T>().Remove(item);
        }

        public async Task<List<T>> GetAll()
        {
            return await context.Set<T>().ToListAsync();
        }

        public async Task<T> GetById(int Id)
        {
            return await context.Set<T>().FindAsync(Id);
        }

        public async Task<int> SaveChanges()
        {
            return await context.SaveChangesAsync();
        }

        public async Task Update(T item)
        {
            context.Set<T>().Update(item);
        }
    }
}
