using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Domain.Entities
{
    public class CourseTag
    {
        public int CourseID { get; set; }
        public int TagID { get; set; }

        public virtual Course? Course { get; set; } 
        public virtual Tag? Tag { get; set; } 
    }
}
