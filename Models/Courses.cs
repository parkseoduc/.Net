using System.ComponentModel.DataAnnotations;

namespace AsmStudent.Models
{
    public class Courses
    {
        [Key]
        public int CourseId { get; set; }

        public string CourseName { get; set; }
        public int Credit { get; set; }
    }
}
