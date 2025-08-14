using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Domain.Entities
{
    public class CourseDeliveryType
    {
        [Key]
        public int CourseDeliveryTypeID { get; set; }

        [Required, StringLength(50), Display(Name = "Course Delivery Type Name")]

        public string CourseDeliveryTypeName { get; set; } = default!;

        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
        public virtual ICollection<CourseOfferDetail> CourseOfferDetails { get; set; } = new List<CourseOfferDetail>();
    }
}
