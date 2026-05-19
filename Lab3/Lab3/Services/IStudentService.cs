using Lab3.Models;

namespace Lab3.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<GetStudentDto>> GetAll();

        Task<GetStudentDto?> GetById(int id);

        Task Add(AddStudentDto entity);

        Task Update(int id, AddStudentDto entity);
        Task Delete(int id);

    }
}
