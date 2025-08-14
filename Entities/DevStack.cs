using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Domain.Entities
{
    public class DevStack
    {
        [Key]
        public int DevStackID { get; set; }

        [Required, StringLength(100)]
        public string DevStackName { get; set; } = string.Empty;

        public ICollection<CourseDevStack> CourseDevStacks { get; set; } = new List<CourseDevStack>();
    }
}
