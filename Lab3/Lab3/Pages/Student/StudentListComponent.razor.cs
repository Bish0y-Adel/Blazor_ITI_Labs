using Lab3.Models;
using Lab3.Services;

using Microsoft.AspNetCore.Components;

namespace Lab3.Pages.Student
{
    public partial class StudentListComponent
    {
        public IEnumerable<GetStudentDto> students { get; set; } = new List<GetStudentDto>();

        [Inject]
        public IStudentService? StudentService { get; set; }

        protected override async Task OnInitializedAsync()
        {
            students = await StudentService!.GetAll();
        }
    }
}
