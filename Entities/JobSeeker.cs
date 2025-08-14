using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Domain.Entities
{
    public class JobSeeker
    {
        [Key]
        public int JobSeekerID { get; set; }

        [StringLength(250)]
        public string SpecialQualification { get; set; } = string.Empty;

        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
