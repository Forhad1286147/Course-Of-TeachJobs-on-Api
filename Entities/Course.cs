using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Domain.Entities
{
    public class Course
    {
        [Key]
        public int CourseID { get; set; }

        [Required, StringLength(200)]
        public string CourseTitle { get; set; } = default!;

        [StringLength(1000)]
        public string CourseDescription { get; set; } = default!;

        [ForeignKey("TrainingProvider")]
        public int TrainingProviderID { get; set; }
      
        [ForeignKey("CourseCategory")]
        public int CourseCategoryID { get; set; }
       
        [ForeignKey("CourseType")]
        public int CourseTypeID { get; set; }
      
        [ForeignKey("Status")]
        public int StatusID { get; set; }

        [Range(1, int.MaxValue)]
        public int DurationWeeks { get; set; }

        public bool IsActive { get; set; } = true;
        [ForeignKey(nameof(CourseDeliveryType))]
        public int CourseDeliveryTypeID { get; set; }
       
        public virtual TrainingProvider? TrainingProvider { get; set; }
        public virtual CourseCategory? CourseCategory { get; set; }
        public virtual CourseType? CourseType { get; set; }
        public virtual Status? Status { get; set; }


        public virtual ICollection<CourseDevStack> CourseDevStacks { get; set; } = new List<CourseDevStack>();

        public virtual ICollection<CourseOfferDetail> CourseOfferDetails { get; set; } = new List<CourseOfferDetail>();
        public virtual ICollection<CourseInstructor> CourseInstructors { get; set; } = new List<CourseInstructor>();
        public virtual ICollection<CourseSkill> CourseSkills { get; set; } = new List<CourseSkill>();
        public virtual ICollection<CourseTag> CourseTags { get; set; } = new List<CourseTag>();
        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
  

    }
}
