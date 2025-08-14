using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TechJobs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ScriptA : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CourseCategories",
                columns: table => new
                {
                    CourseCategoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseCategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseCategories", x => x.CourseCategoryID);
                });

            migrationBuilder.CreateTable(
                name: "courseDeliveryTypes",
                columns: table => new
                {
                    CourseDeliveryTypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseDeliveryTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_courseDeliveryTypes", x => x.CourseDeliveryTypeID);
                });

            migrationBuilder.CreateTable(
                name: "CourseTypes",
                columns: table => new
                {
                    CourseTypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseTypes", x => x.CourseTypeID);
                });

            migrationBuilder.CreateTable(
                name: "DevStacks",
                columns: table => new
                {
                    DevStackID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DevStackName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DevStacks", x => x.DevStackID);
                });

            migrationBuilder.CreateTable(
                name: "DocumentFiles",
                columns: table => new
                {
                    DocumentFileID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentFileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentFiles", x => x.DocumentFileID);
                });

            migrationBuilder.CreateTable(
                name: "JobSeekers",
                columns: table => new
                {
                    JobSeekerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SpecialQualification = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobSeekers", x => x.JobSeekerID);
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                columns: table => new
                {
                    SkillID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SkillName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.SkillID);
                });

            migrationBuilder.CreateTable(
                name: "Statuses",
                columns: table => new
                {
                    StatusID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Statuses", x => x.StatusID);
                });

            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    TagID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TagName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.TagID);
                });

            migrationBuilder.CreateTable(
                name: "TrainingProviders",
                columns: table => new
                {
                    TrainingProviderID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrainingProviderName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    TrainingProviderDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Website = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingProviders", x => x.TrainingProviderID);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserID);
                });

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    CourseID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CourseDescription = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    TrainingProviderID = table.Column<int>(type: "int", nullable: false),
                    CourseCategoryID = table.Column<int>(type: "int", nullable: false),
                    CourseTypeID = table.Column<int>(type: "int", nullable: false),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    DurationWeeks = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CourseDeliveryTypeID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.CourseID);
                    table.ForeignKey(
                        name: "FK_Courses_CourseCategories_CourseCategoryID",
                        column: x => x.CourseCategoryID,
                        principalTable: "CourseCategories",
                        principalColumn: "CourseCategoryID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Courses_CourseTypes_CourseTypeID",
                        column: x => x.CourseTypeID,
                        principalTable: "CourseTypes",
                        principalColumn: "CourseTypeID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Courses_Statuses_StatusID",
                        column: x => x.StatusID,
                        principalTable: "Statuses",
                        principalColumn: "StatusID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Courses_TrainingProviders_TrainingProviderID",
                        column: x => x.TrainingProviderID,
                        principalTable: "TrainingProviders",
                        principalColumn: "TrainingProviderID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Courses_courseDeliveryTypes_CourseDeliveryTypeID",
                        column: x => x.CourseDeliveryTypeID,
                        principalTable: "courseDeliveryTypes",
                        principalColumn: "CourseDeliveryTypeID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Instructors",
                columns: table => new
                {
                    InstructorID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    DocumentFileID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Instructors", x => x.InstructorID);
                    table.ForeignKey(
                        name: "FK_Instructors_DocumentFiles_DocumentFileID",
                        column: x => x.DocumentFileID,
                        principalTable: "DocumentFiles",
                        principalColumn: "DocumentFileID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Instructors_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourseDevStacks",
                columns: table => new
                {
                    CourseID = table.Column<int>(type: "int", nullable: false),
                    DevStackID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseDevStacks", x => new { x.CourseID, x.DevStackID });
                    table.ForeignKey(
                        name: "FK_CourseDevStacks_Courses_CourseID",
                        column: x => x.CourseID,
                        principalTable: "Courses",
                        principalColumn: "CourseID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CourseDevStacks_DevStacks_DevStackID",
                        column: x => x.DevStackID,
                        principalTable: "DevStacks",
                        principalColumn: "DevStackID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourseOfferDetails",
                columns: table => new
                {
                    CourseOfferDetailID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseID = table.Column<int>(type: "int", nullable: false),
                    CourseDeliveryTypeID = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Discount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EnrollmentStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EnrollmentEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EnrollmentLimit = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseOfferDetails", x => x.CourseOfferDetailID);
                    table.ForeignKey(
                        name: "FK_CourseOfferDetails_Courses_CourseID",
                        column: x => x.CourseID,
                        principalTable: "Courses",
                        principalColumn: "CourseID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CourseOfferDetails_courseDeliveryTypes_CourseDeliveryTypeID",
                        column: x => x.CourseDeliveryTypeID,
                        principalTable: "courseDeliveryTypes",
                        principalColumn: "CourseDeliveryTypeID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CourseSkills",
                columns: table => new
                {
                    CourseID = table.Column<int>(type: "int", nullable: false),
                    SkillID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseSkills", x => new { x.CourseID, x.SkillID });
                    table.ForeignKey(
                        name: "FK_CourseSkills_Courses_CourseID",
                        column: x => x.CourseID,
                        principalTable: "Courses",
                        principalColumn: "CourseID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CourseSkills_Skills_SkillID",
                        column: x => x.SkillID,
                        principalTable: "Skills",
                        principalColumn: "SkillID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourseTags",
                columns: table => new
                {
                    CourseID = table.Column<int>(type: "int", nullable: false),
                    TagID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseTags", x => new { x.CourseID, x.TagID });
                    table.ForeignKey(
                        name: "FK_CourseTags_Courses_CourseID",
                        column: x => x.CourseID,
                        principalTable: "Courses",
                        principalColumn: "CourseID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CourseTags_Tags_TagID",
                        column: x => x.TagID,
                        principalTable: "Tags",
                        principalColumn: "TagID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Enrollments",
                columns: table => new
                {
                    EnrollmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobSeekerID = table.Column<int>(type: "int", nullable: false),
                    CourseID = table.Column<int>(type: "int", nullable: false),
                    EnrollmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    DocumentFileID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enrollments", x => x.EnrollmentID);
                    table.ForeignKey(
                        name: "FK_Enrollments_Courses_CourseID",
                        column: x => x.CourseID,
                        principalTable: "Courses",
                        principalColumn: "CourseID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Enrollments_DocumentFiles_DocumentFileID",
                        column: x => x.DocumentFileID,
                        principalTable: "DocumentFiles",
                        principalColumn: "DocumentFileID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Enrollments_JobSeekers_JobSeekerID",
                        column: x => x.JobSeekerID,
                        principalTable: "JobSeekers",
                        principalColumn: "JobSeekerID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Enrollments_Statuses_StatusID",
                        column: x => x.StatusID,
                        principalTable: "Statuses",
                        principalColumn: "StatusID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CourseInstructors",
                columns: table => new
                {
                    CourseID = table.Column<int>(type: "int", nullable: false),
                    InstructorID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseInstructors", x => new { x.CourseID, x.InstructorID });
                    table.ForeignKey(
                        name: "FK_CourseInstructors_Courses_CourseID",
                        column: x => x.CourseID,
                        principalTable: "Courses",
                        principalColumn: "CourseID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CourseInstructors_Instructors_InstructorID",
                        column: x => x.InstructorID,
                        principalTable: "Instructors",
                        principalColumn: "InstructorID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "CourseCategories",
                columns: new[] { "CourseCategoryID", "CourseCategoryName" },
                values: new object[,]
                {
                    { 1, "Software Development" },
                    { 2, "UI/UX Design" },
                    { 3, "Data Science" }
                });

            migrationBuilder.InsertData(
                table: "CourseTypes",
                columns: new[] { "CourseTypeID", "CourseTypeName" },
                values: new object[,]
                {
                    { 1, "Full-Time" },
                    { 2, "Part-Time" },
                    { 3, "Self-Paced" }
                });

            migrationBuilder.InsertData(
                table: "DevStacks",
                columns: new[] { "DevStackID", "DevStackName" },
                values: new object[,]
                {
                    { 1, "Frontend" },
                    { 2, "Backend" },
                    { 3, "Full Stack" },
                    { 4, "Mobile" }
                });

            migrationBuilder.InsertData(
                table: "DocumentFiles",
                columns: new[] { "DocumentFileID", "DocumentFileName" },
                values: new object[,]
                {
                    { 1, "Resume_JohnDoe.pdf" },
                    { 2, "Certificate_CSharpBasics.pdf" },
                    { 3, "Resume_JaneSmith.pdf" }
                });

            migrationBuilder.InsertData(
                table: "JobSeekers",
                columns: new[] { "JobSeekerID", "SpecialQualification" },
                values: new object[,]
                {
                    { 1, "Certified Java Developer" },
                    { 2, "AWS Cloud Practitioner" },
                    { 3, "Full Stack Developer" }
                });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "SkillID", "SkillName" },
                values: new object[,]
                {
                    { 1, "C#" },
                    { 2, "ASP.NET Core" },
                    { 3, "Entity Framework Core" },
                    { 4, "JavaScript" },
                    { 5, "React" }
                });

            migrationBuilder.InsertData(
                table: "Statuses",
                columns: new[] { "StatusID", "StatusName" },
                values: new object[,]
                {
                    { 1, "Active" },
                    { 2, "Inactive" },
                    { 3, "Completed" },
                    { 4, "Cancelled" }
                });

            migrationBuilder.InsertData(
                table: "Tags",
                columns: new[] { "TagID", "TagName" },
                values: new object[,]
                {
                    { 1, "Beginner" },
                    { 2, "Advanced" }
                });

            migrationBuilder.InsertData(
                table: "TrainingProviders",
                columns: new[] { "TrainingProviderID", "TrainingProviderDescription", "TrainingProviderName", "Website" },
                values: new object[,]
                {
                    { 1, "Leading provider of technology training.", "Tech Academy", "https://techacademy.example.com" },
                    { 2, "Experts in coding bootcamps and professional development.", "Code Masters", "https://codemasters.example.com" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserID", "FullName" },
                values: new object[,]
                {
                    { 1, "Alice Johnson" },
                    { 2, "Bob Smith" }
                });

            migrationBuilder.InsertData(
                table: "courseDeliveryTypes",
                columns: new[] { "CourseDeliveryTypeID", "CourseDeliveryTypeName" },
                values: new object[,]
                {
                    { 1, "Online" },
                    { 2, "In-Person" },
                    { 3, "Hybrid" }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "CourseID", "CourseCategoryID", "CourseDeliveryTypeID", "CourseDescription", "CourseTitle", "CourseTypeID", "DurationWeeks", "IsActive", "StatusID", "TrainingProviderID" },
                values: new object[,]
                {
                    { 1, 1, 1, "Learn the fundamentals of C# programming language.", "Introduction to C#", 1, 6, true, 1, 1 },
                    { 2, 1, 1, "Build modern web applications using ASP.NET Core.", "ASP.NET Core Web Development", 2, 8, true, 1, 2 }
                });

            migrationBuilder.InsertData(
                table: "Instructors",
                columns: new[] { "InstructorID", "Bio", "DocumentFileID", "UserID" },
                values: new object[,]
                {
                    { 1, "Experienced .NET developer and trainer.", 1, 1 },
                    { 2, "Expert in frontend development and UX.", 2, 2 }
                });

            migrationBuilder.InsertData(
                table: "CourseDevStacks",
                columns: new[] { "CourseID", "DevStackID" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 }
                });

            migrationBuilder.InsertData(
                table: "CourseInstructors",
                columns: new[] { "CourseID", "InstructorID" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 }
                });

            migrationBuilder.InsertData(
                table: "CourseOfferDetails",
                columns: new[] { "CourseOfferDetailID", "CourseDeliveryTypeID", "CourseID", "Discount", "EnrollmentEndDate", "EnrollmentLimit", "EnrollmentStartDate", "Price" },
                values: new object[,]
                {
                    { 1, 1, 1, 50.00m, new DateTime(2025, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 499.99m },
                    { 2, 2, 1, 0m, new DateTime(2025, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 25, new DateTime(2025, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 599.99m }
                });

            migrationBuilder.InsertData(
                table: "CourseSkills",
                columns: new[] { "CourseID", "SkillID" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 }
                });

            migrationBuilder.InsertData(
                table: "Enrollments",
                columns: new[] { "EnrollmentID", "CompletionDate", "CourseID", "DocumentFileID", "EnrollmentDate", "JobSeekerID", "StatusID" },
                values: new object[,]
                {
                    { 1, null, 1, 1, new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 2, new DateTime(2024, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CourseDevStacks_DevStackID",
                table: "CourseDevStacks",
                column: "DevStackID");

            migrationBuilder.CreateIndex(
                name: "IX_CourseInstructors_InstructorID",
                table: "CourseInstructors",
                column: "InstructorID");

            migrationBuilder.CreateIndex(
                name: "IX_CourseOfferDetails_CourseDeliveryTypeID",
                table: "CourseOfferDetails",
                column: "CourseDeliveryTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_CourseOfferDetails_CourseID",
                table: "CourseOfferDetails",
                column: "CourseID");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_CourseCategoryID",
                table: "Courses",
                column: "CourseCategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_CourseDeliveryTypeID",
                table: "Courses",
                column: "CourseDeliveryTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_CourseTypeID",
                table: "Courses",
                column: "CourseTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_StatusID",
                table: "Courses",
                column: "StatusID");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_TrainingProviderID",
                table: "Courses",
                column: "TrainingProviderID");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSkills_SkillID",
                table: "CourseSkills",
                column: "SkillID");

            migrationBuilder.CreateIndex(
                name: "IX_CourseTags_TagID",
                table: "CourseTags",
                column: "TagID");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_CourseID",
                table: "Enrollments",
                column: "CourseID");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_DocumentFileID",
                table: "Enrollments",
                column: "DocumentFileID");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_JobSeekerID",
                table: "Enrollments",
                column: "JobSeekerID");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_StatusID",
                table: "Enrollments",
                column: "StatusID");

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_DocumentFileID",
                table: "Instructors",
                column: "DocumentFileID");

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_UserID",
                table: "Instructors",
                column: "UserID");

            #region 
            // AddSkill

            migrationBuilder.Sql(@"
         CREATE PROCEDURE AddSkill
             @SkillName NVARCHAR(100)
         AS
         BEGIN
             INSERT INTO Skills (SkillName)
             VALUES (@SkillName);
             SELECT SCOPE_IDENTITY() AS NewSkillID;
         END
     ");


            migrationBuilder.Sql(@"
         CREATE PROCEDURE GetSkills
         AS
         BEGIN
             SELECT SkillID, SkillName
             FROM Skills;
         END
     ");


            migrationBuilder.Sql(@"
         CREATE PROCEDURE UpdateSkill
             @SkillID INT,
             @SkillName NVARCHAR(100)
         AS
         BEGIN
             UPDATE Skills
             SET SkillName = @SkillName
             WHERE SkillID = @SkillID;
         END
     ");


            migrationBuilder.Sql(@"
         CREATE PROCEDURE DeleteSkill
             @SkillID INT
         AS
         BEGIN
             DELETE FROM Skills
             WHERE SkillID = @SkillID;
         END
     ");
            #endregion

            #region Store Procedure for Training Provaider 

            migrationBuilder.Sql(@"
          CREATE PROCEDURE AddTrainingProvider
              @TrainingProviderName NVARCHAR(150),
              @TrainingProviderDescription NVARCHAR(500),
              @Website NVARCHAR(255)
          AS
          BEGIN
              INSERT INTO TrainingProviders (TrainingProviderName, TrainingProviderDescription, Website)
              VALUES (@TrainingProviderName, @TrainingProviderDescription, @Website);
              SELECT SCOPE_IDENTITY() AS NewTrainingProviderID;
          END
      ");


            migrationBuilder.Sql(@"
          CREATE PROCEDURE GetTrainingProviders
          AS
          BEGIN
              SELECT TrainingProviderID, TrainingProviderName, TrainingProviderDescription, Website
              FROM TrainingProviders;
          END
      ");


            migrationBuilder.Sql(@"
          CREATE PROCEDURE UpdateTrainingProvider
              @TrainingProviderID INT,
              @TrainingProviderName NVARCHAR(150),
              @TrainingProviderDescription NVARCHAR(500),
              @Website NVARCHAR(255)
          AS
          BEGIN
              UPDATE TrainingProviders
              SET TrainingProviderName = @TrainingProviderName,
                  TrainingProviderDescription = @TrainingProviderDescription,
                  Website = @Website
              WHERE TrainingProviderID = @TrainingProviderID;
          END
      ");


            migrationBuilder.Sql(@"
          CREATE PROCEDURE DeleteTrainingProvider
              @TrainingProviderID INT
          AS
          BEGIN
              DELETE FROM TrainingProviders
              WHERE TrainingProviderID = @TrainingProviderID;
          END
      ");
            #endregion

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourseDevStacks");

            migrationBuilder.DropTable(
                name: "CourseInstructors");

            migrationBuilder.DropTable(
                name: "CourseOfferDetails");

            migrationBuilder.DropTable(
                name: "CourseSkills");

            migrationBuilder.DropTable(
                name: "CourseTags");

            migrationBuilder.DropTable(
                name: "Enrollments");

            migrationBuilder.DropTable(
                name: "DevStacks");

            migrationBuilder.DropTable(
                name: "Instructors");

            migrationBuilder.DropTable(
                name: "Skills");

            migrationBuilder.DropTable(
                name: "Tags");

            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "JobSeekers");

            migrationBuilder.DropTable(
                name: "DocumentFiles");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "CourseCategories");

            migrationBuilder.DropTable(
                name: "CourseTypes");

            migrationBuilder.DropTable(
                name: "Statuses");

            migrationBuilder.DropTable(
                name: "TrainingProviders");

            migrationBuilder.DropTable(
                name: "courseDeliveryTypes");

            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS AddSkill");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS GetSkills");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS UpdateSkill");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS DeleteSkill");

            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS AddTrainingProvider");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS GetTrainingProviders");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS UpdateTrainingProvider");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS DeleteTrainingProvider");
        }
    }
}
