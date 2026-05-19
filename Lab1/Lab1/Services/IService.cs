namespace Lab1.Services
{
    public interface IService<T> where T : class
    {
        ICollection<T> GetAll();
        T GetById(int id);
    }
}
