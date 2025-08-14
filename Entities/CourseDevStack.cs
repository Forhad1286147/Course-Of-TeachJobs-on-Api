using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Domain.Entities
{
    public class CourseDevStack
    {
        public int CourseID { get; set; }
        public int DevStackID { get; set; }

        // Navigation Properties
        public virtual Course? Course { get; set; }
        public virtual DevStack?  DevStack { get; set; }
    }
}
