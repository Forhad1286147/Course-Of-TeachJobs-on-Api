using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechJobs.Domain.Entities;
using TechJobs.Infrastructure.Repositories.GenericRepository.Interfaces;
using TechJobs.Infrastructure.Repositories.SPGenericRepository.Interfaces;


namespace TechJobs.Infrastructure.UnitOfWork
{
   public interface IUnitOfWork: IDisposable
    {
        IGenericRepository<Course> Courses { get; }
        IGenericRepository<CourseSkill> CourseSkills { get; }
        IGenericRepository<CourseTag> CourseTags { get; }
        IGenericRepository<CourseDevStack> CourseDevStacks { get; }
        IGenericRepository<Instructor> Instructors { get; }
        IGenericRepository<CourseInstructor> CourseInstructors { get; }
        IGenericRepository<TrainingProvider> TrainingProviders { get; }
        IGenericRepository<CourseCategory> CourseCategories { get; }
        IGenericRepository<CourseType> CourseTypes { get; }

        Task SaveAsync();

   }
}
