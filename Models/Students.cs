using System.ComponentModel.DataAnnotations;

namespace AsmStudent.Models
{
    public class Students
    {
        [Key]
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
    }
}
