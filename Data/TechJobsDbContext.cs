using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TechJobs.Domain.Entities;

namespace TechJobs.Infrastructure.Data
{
   public class TechJobsDbContext : DbContext
   {
      public TechJobsDbContext(DbContextOptions<TechJobsDbContext> options)  : base(options)
      {
      }

        #region // DbSets
        public DbSet<Course> Courses { get; set; }
  
        public DbSet<CourseCategory> CourseCategories { get; set; }
        public DbSet<CourseDeliveryType> courseDeliveryTypes { get; set; }
        public DbSet<CourseDevStack> CourseDevStacks { get; set; }
        public DbSet<CourseInstructor> CourseInstructors { get; set; }
        public DbSet<CourseOfferDetail> CourseOfferDetails { get; set; }
        public DbSet<CourseSkill> CourseSkills { get; set; }
        public DbSet<CourseTag> CourseTags { get; set; }
        public DbSet<CourseType> CourseTypes { get; set; }
        public DbSet<DevStack> DevStacks { get; set; }
        public DbSet<DocumentFile> DocumentFiles { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<JobSeeker> JobSeekers { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<Status> Statuses { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<TrainingProvider> TrainingProviders { get; set; }
        public DbSet<User> Users { get; set; }
        #endregion

        #region
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CourseDevStack>()
      .HasKey(c => new { c.CourseID, c.DevStackID });

            modelBuilder.Entity<CourseInstructor>()
                .HasKey(ci => new { ci.CourseID, ci.InstructorID });

            modelBuilder.Entity<CourseSkill>()
                .HasKey(cs => new { cs.CourseID, cs.SkillID });

            modelBuilder.Entity<CourseSkill>()
                .HasOne(cs => cs.Course)
                .WithMany(c => c.CourseSkills)
                .HasForeignKey(cs => cs.CourseID);

            modelBuilder.Entity<CourseSkill>()
                .HasOne(cs => cs.Skill)
                .WithMany(s => s.CourseSkills)
                .HasForeignKey(cs => cs.SkillID);

            modelBuilder.Entity<CourseTag>()
    .HasKey(ct => new { ct.CourseID, ct.TagID });



            #region seed data


            modelBuilder.Entity<CourseCategory>().HasData(
     new CourseCategory { CourseCategoryID = 1, CourseCategoryName = "Software Development" },
     new CourseCategory { CourseCategoryID = 2, CourseCategoryName = "UI/UX Design" },
     new CourseCategory { CourseCategoryID = 3, CourseCategoryName = "Data Science" }
 );

            modelBuilder.Entity<CourseDeliveryType>().HasData(
       new CourseDeliveryType
       {
           CourseDeliveryTypeID = 1,
           CourseDeliveryTypeName = "Online"
       },
       new CourseDeliveryType
       {
           CourseDeliveryTypeID = 2,
           CourseDeliveryTypeName = "In-Person"
       },
       new CourseDeliveryType
       {
           CourseDeliveryTypeID = 3,
           CourseDeliveryTypeName = "Hybrid"
       }
   );
            modelBuilder.Entity<CourseDevStack>().HasData(
    new CourseDevStack
    {
        CourseID = 1,
        DevStackID = 1
    },
    new CourseDevStack
    {
        CourseID = 1,
        DevStackID = 2
    }
);
            modelBuilder.Entity<CourseInstructor>().HasData(
    new CourseInstructor
    {
        CourseID = 1,
        InstructorID = 1
    },
    new CourseInstructor
    {
        CourseID = 1,
        InstructorID = 2
    }
);
            modelBuilder.Entity<CourseOfferDetail>().HasData(
    new CourseOfferDetail
    {
        CourseOfferDetailID = 1,
        CourseID = 1, // must match a seeded Course
        CourseDeliveryTypeID = 1, // must match a seeded CourseDeliveryType
        Price = 499.99m,
        Discount = 50.00m,
        EnrollmentStartDate = new DateTime(2025, 7, 1),
        EnrollmentEndDate = new DateTime(2025, 7, 31),
        EnrollmentLimit = 30
    },
    new CourseOfferDetail
    {
        CourseOfferDetailID = 2,
        CourseID = 1,
        CourseDeliveryTypeID = 2,
        Price = 599.99m,
        Discount = 0m,
        EnrollmentStartDate = new DateTime(2025, 8, 1),
        EnrollmentEndDate = new DateTime(2025, 8, 30),
        EnrollmentLimit = 25
    }
);
            modelBuilder.Entity<CourseSkill>().HasData(
                new CourseSkill
                {
                    CourseID = 1,
                    SkillID = 1
                },
                new CourseSkill
                {
                    CourseID = 1,
                    SkillID = 2
                }
            );
            modelBuilder.Entity<Tag>().HasData(
                new Tag { TagID = 1, TagName = "Beginner" },
                new Tag { TagID = 2, TagName = "Advanced" }
            );
            modelBuilder.Entity<CourseType>().HasData(
        new CourseType
        {
            CourseTypeID = 1,
            CourseTypeName = "Full-Time"
        },
        new CourseType
        {
            CourseTypeID = 2,
            CourseTypeName = "Part-Time"
        },
        new CourseType
        {
            CourseTypeID = 3,
            CourseTypeName = "Self-Paced"
        }
    );
            modelBuilder.Entity<DevStack>().HasData(
    new DevStack { DevStackID = 1, DevStackName = "Frontend" },
    new DevStack { DevStackID = 2, DevStackName = "Backend" },
    new DevStack { DevStackID = 3, DevStackName = "Full Stack" },
    new DevStack { DevStackID = 4, DevStackName = "Mobile" }
);
            modelBuilder.Entity<DocumentFile>().HasData(
    new DocumentFile { DocumentFileID = 1, DocumentFileName = "Resume_JohnDoe.pdf" },
    new DocumentFile { DocumentFileID = 2, DocumentFileName = "Certificate_CSharpBasics.pdf" },
    new DocumentFile { DocumentFileID = 3, DocumentFileName = "Resume_JaneSmith.pdf" }
);
            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment
                {
                    EnrollmentID = 1,
                    JobSeekerID = 1,         // Must exist in JobSeeker table
                    CourseID = 1,            // Must exist in Course table
                    EnrollmentDate = new DateTime(2024, 1, 15),
                    CompletionDate = null,
                    StatusID = 1,            // Must exist in Status table
                    DocumentFileID = 1       // Must exist in DocumentFile table
                },
                new Enrollment
                {
                    EnrollmentID = 2,
                    JobSeekerID = 2,
                    CourseID = 1,
                    EnrollmentDate = new DateTime(2024, 2, 10),
                    CompletionDate = new DateTime(2024, 5, 10),
                    StatusID = 2,
                    DocumentFileID = 2
                }
            );
            modelBuilder.Entity<Instructor>().HasData(
                new Instructor
                {
                    InstructorID = 1,
                    UserID = 1,                // Must exist in User table
                    Bio = "Experienced .NET developer and trainer.",
                    DocumentFileID = 1         // Must exist in DocumentFile table
                },
                new Instructor
                {
                    InstructorID = 2,
                    UserID = 2,
                    Bio = "Expert in frontend development and UX.",
                    DocumentFileID = 2
                }
            );
            modelBuilder.Entity<JobSeeker>().HasData(
                new JobSeeker
                {
                    JobSeekerID = 1,
                    SpecialQualification = "Certified Java Developer"
                },
                new JobSeeker
                {
                    JobSeekerID = 2,
                    SpecialQualification = "AWS Cloud Practitioner"
                },
                new JobSeeker
                {
                    JobSeekerID = 3,
                    SpecialQualification = "Full Stack Developer"
                }
            );
            modelBuilder.Entity<Skill>().HasData(
                new Skill { SkillID = 1, SkillName = "C#" },
                new Skill { SkillID = 2, SkillName = "ASP.NET Core" },
                new Skill { SkillID = 3, SkillName = "Entity Framework Core" },
                new Skill { SkillID = 4, SkillName = "JavaScript" },
                new Skill { SkillID = 5, SkillName = "React" }
            );
            modelBuilder.Entity<Status>().HasData(
                new Status { StatusID = 1, StatusName = "Active" },
                new Status { StatusID = 2, StatusName = "Inactive" },
                new Status { StatusID = 3, StatusName = "Completed" },
                new Status { StatusID = 4, StatusName = "Cancelled" }
            );
           
            modelBuilder.Entity<TrainingProvider>().HasData(
                new TrainingProvider
                {
                    TrainingProviderID = 1,
                    TrainingProviderName = "Tech Academy",
                    TrainingProviderDescription = "Leading provider of technology training.",
                    Website = "https://techacademy.example.com"
                },
                new TrainingProvider
                {
                    TrainingProviderID = 2,
                    TrainingProviderName = "Code Masters",
                    TrainingProviderDescription = "Experts in coding bootcamps and professional development.",
                    Website = "https://codemasters.example.com"
                }
            );
            modelBuilder.Entity<User>().HasData(
                new User { UserID = 1, FullName = "Alice Johnson" },
                new User { UserID = 2, FullName = "Bob Smith" }
            );

            modelBuilder.Entity<Course>().HasData(
    new Course
    {
        CourseID = 1,
        CourseTitle = "Introduction to C#",
        CourseDescription = "Learn the fundamentals of C# programming language.",
        TrainingProviderID = 1,
        CourseCategoryID = 1,
        CourseTypeID = 1,
        StatusID = 1, // e.g., Active
        DurationWeeks = 6,
        IsActive = true,
        CourseDeliveryTypeID = 1
    },
    new Course
    {
        CourseID = 2,
        CourseTitle = "ASP.NET Core Web Development",
        CourseDescription = "Build modern web applications using ASP.NET Core.",
        TrainingProviderID = 2,
        CourseCategoryID = 1,
        CourseTypeID = 2,
        StatusID = 1,
        DurationWeeks = 8,
        IsActive = true,
        CourseDeliveryTypeID = 1
    }
);

            #endregion

        }


        #endregion




    }
}
