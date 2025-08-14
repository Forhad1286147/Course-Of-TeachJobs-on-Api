using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Domain.Entities
{
    public class Instructor
    {
        [Key]
        public int InstructorID { get; set; }
        [ForeignKey(nameof(User))]
        public int UserID { get; set; }

        [StringLength(1000)]
        public string Bio { get; set; } = default!;
        [ForeignKey("DocumentFile")]
        public int DocumentFileID { get; set; }

        public virtual User? User { get; set; } = null!;
        public virtual DocumentFile? DocumentFile { get; set; }

        public virtual ICollection<CourseInstructor> CourseInstructors { get; set; } = new List<CourseInstructor>();
    }
}
