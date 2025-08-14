using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Domain.Entities
{
    public class CourseOfferDetail
    {
        [Key]
        public int CourseOfferDetailID { get; set; }


        [ForeignKey(nameof(Course))]
        public int CourseID { get; set; }


        [ForeignKey(nameof(CourseDeliveryType))]
        public int CourseDeliveryTypeID { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; } = 0m;

        public DateTime? EnrollmentStartDate { get; set; } = DateTime.Now;

        public DateTime? EnrollmentEndDate { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Enrollment limit must be at least 1.")]
        public int EnrollmentLimit { get; set; }

        public virtual Course? Course { get; set; }
        public virtual CourseDeliveryType? CourseDeliveryType { get; set; }
        
    }
}
