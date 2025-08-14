using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Domain.Entities
{
    public class Enrollment
    {
        [Key]
        public int EnrollmentID { get; set; }


        [ForeignKey(nameof(JobSeeker))]
        public int JobSeekerID { get; set; }


        [ForeignKey(nameof(Course))]
        public int CourseID { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EnrollmentDate { get; set; }

        public DateTime? CompletionDate { get; set; }


        [ForeignKey(nameof(Status))]
        public int StatusID { get; set; }

        [ForeignKey(nameof(DocumentFile))]
        public int DocumentFileID { get; set; }

        public virtual JobSeeker? JobSeeker { get; set; } 
        public virtual Course? Course { get; set; }
        public virtual Status? Status { get; set; } 
        public virtual DocumentFile? DocumentFile { get; set; }
    }
}
