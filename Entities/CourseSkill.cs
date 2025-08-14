using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Domain.Entities
{
    public class CourseSkill
    {
        public int CourseID { get; set; }
        public int SkillID { get; set; }

        public virtual Course? Course { get; set; }
        public virtual Skill? Skill { get; set; }
    }
}
