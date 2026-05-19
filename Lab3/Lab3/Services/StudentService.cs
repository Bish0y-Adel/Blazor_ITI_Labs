using Lab3.Models;

using System.Net.Http.Json;

namespace Lab3.Services
{
    public class StudentService : IStudentService
    {

        private readonly HttpClient _httpClient;

        public StudentService(HttpClient httpClient)
        { 
            _httpClient = httpClient; 
        }


        public Task Add(AddStudentDto entity)
        {
            throw new NotImplementedException();   

        }

        public Task Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<GetStudentDto>> GetAll()
        {
            return _httpClient.GetFromJsonAsync<IEnumerable<GetStudentDto>>("Student");
        }

        public Task<GetStudentDto?> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task Update(int id, AddStudentDto entity)
        {
            throw new NotImplementedException();
        }
    }
}
