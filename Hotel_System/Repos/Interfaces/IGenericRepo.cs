namespace Hotel_System.Repos.Interfaces
{
    public interface IGenericRepo<T> where T : class
    {
        Task Add(T item);
        Task<List<T>> GetAll();
        Task<T> GetById(int Id);
        Task Update(T item);
        Task Delete(T item);
        Task<int> SaveChanges();
    }
}
