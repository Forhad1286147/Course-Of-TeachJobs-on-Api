using Microsoft.EntityFrameworkCore;
using TechJobs.Domain.Entities;
using TechJobs.Infrastructure.Data;
using TechJobs.Infrastructure.Repositories.GenericRepository.Implementation;
using TechJobs.Infrastructure.Repositories.GenericRepository.Interfaces;
using TechJobs.Infrastructure.Repositories.SPGenericRepository.Interfaces;

namespace TechJobs.Infrastructure.UnitOfWork
{
   public class UnitOfWork : IUnitOfWork
   {
      private readonly TechJobsDbContext _db ;
      private readonly IGenericStoredProcedureRepository spRepo;
        public IGenericRepository<Course> Courses { get; private set; }
        public IGenericRepository<CourseSkill> CourseSkills { get; private set; }
        public IGenericRepository<CourseTag> CourseTags { get; private set; }
        public IGenericRepository<CourseDevStack> CourseDevStacks { get; private set; }
        public IGenericRepository<Instructor> Instructors { get; private set; }
        public IGenericRepository<CourseInstructor> CourseInstructors { get; private set; }
        public IGenericRepository<TrainingProvider> TrainingProviders { get; private set; }
        public IGenericRepository<CourseCategory> CourseCategories { get; private set; }
        public IGenericRepository<CourseType> CourseTypes { get; private set; }


        public UnitOfWork(TechJobsDbContext db, IGenericStoredProcedureRepository spRepo)
      {
             _db = db;
            this.spRepo = spRepo;


            #region forhad(sirajgonj)

            Courses = new GenericRepository<Course>(_db);
            CourseSkills = new GenericRepository<CourseSkill>(_db);
            CourseTags = new GenericRepository<CourseTag>(_db);
            CourseDevStacks = new GenericRepository<CourseDevStack>(_db);
            Instructors = new GenericRepository<Instructor>(_db);
            CourseInstructors = new GenericRepository<CourseInstructor>(_db);
            TrainingProviders = new GenericRepository<TrainingProvider>(_db);
            CourseCategories = new GenericRepository<CourseCategory>(_db);
            CourseTypes = new GenericRepository<CourseType>(_db);


            #endregion



        }

        public async Task SaveAsync()
      {
         await _db.SaveChangesAsync();
      }

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}
