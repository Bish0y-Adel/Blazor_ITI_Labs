using System.ComponentModel;

namespace Lab3.Models
{
    public class GetStudentDto
    {
        public int stId { get; set; }

        public string stFname { get; set; }

        public string stLname { get; set; }

        public string stAddress { get; set; }

        public int? stAge { get; set; }  

        public string departmentName { get; set; }

        public string supervisorName { get; set; }

    }
}

