using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Domain.Entities
{
    public class CourseCategory
    {
        [Key]
        public int CourseCategoryID { get; set; }

        [Required, StringLength(100)]
        public string CourseCategoryName { get; set; } = string.Empty;

        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
