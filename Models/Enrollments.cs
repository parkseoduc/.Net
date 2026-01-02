using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace AsmStudent.Models
{
    public class Enrollments
    {
        [Key]
        public int EnrollmentId { get; set; }

        public int? StudentId { get; set; }
        public int? CourseId { get; set; }

        public DateTime EnrollDate { get; set; }

        [ForeignKey("StudentId")]
        [JsonIgnore]
        public Students? Students { get; set; }

        [ForeignKey("CourseId")]
        [JsonIgnore]
        public Courses? Courses { get; set; }
    }
}
