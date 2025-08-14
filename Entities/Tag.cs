using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Domain.Entities
{
    public class Tag
    {
        [Key]
        public int TagID { get; set; }

        [Required, StringLength(100)]
        public string TagName { get; set; } = string.Empty;

        public virtual ICollection<CourseTag> CourseTags { get; set; } = new List<CourseTag>();
    }
}
