using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Domain.Entities
{
    public class DocumentFile
    {
        [Key]
        public int DocumentFileID { get; set; }

        [Required, StringLength(255)]
        public string DocumentFileName { get; set; } = string.Empty;

        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public virtual ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
    }
}
