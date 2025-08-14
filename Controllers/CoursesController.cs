using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TechJobs.Domain.Entities;
using TechJobs.Infrastructure.UnitOfWork;

namespace TechJobs.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CoursesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/courses
        [HttpGet]
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _unitOfWork.Courses.GetAllAsync(includeProperties: "CourseCategory,CourseType,Status");
            return Ok(courses);
        }

        // GET: api/courses/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourse(int id)
        {
            var course = await _unitOfWork.Courses.GetAsync(c => c.CourseID == id,
                includeProperties: "CourseCategory,CourseType,Status,CourseSkills");

            if (course == null)
                return NotFound();

            return Ok(course);
        }

        // POST: api/courses
        [HttpPost]
        public async Task<IActionResult> CreateCourse([FromBody] Course course)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _unitOfWork.Courses.AddAsync(course);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(GetCourse), new { id = course.CourseID }, course);
        }

        // PUT: api/courses/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] Course course)
        {
            if (id != course.CourseID)
                return BadRequest();

            _unitOfWork.Courses.Update(course);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        // DELETE: api/courses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var course = await _unitOfWork.Courses.GetAsync(c => c.CourseID == id);
            if (course == null)
                return NotFound();

            _unitOfWork.Courses.Delete(course);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }

}
