using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Domain.Entities
{
    public class TrainingProvider
    {
        [Key]
        public int TrainingProviderID { get; set; }

        [Required, StringLength(150)]
        public string TrainingProviderName { get; set; } = default!;

        [StringLength(500)]
        public string TrainingProviderDescription { get; set; } = default!;

        [StringLength(255)]
        public string Website { get; set; } = string.Empty;

        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
