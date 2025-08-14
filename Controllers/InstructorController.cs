using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TechJobs.Domain.Entities;
using TechJobs.Infrastructure.UnitOfWork;

namespace TechJobs.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstructorController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public InstructorController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/instructor
        [HttpGet]
        public async Task<IActionResult> GetInstructors()
        {
            var instructors = await _unitOfWork.Instructors.GetAllAsync(includeProperties: "User,DocumentFile");
            return Ok(instructors);
        }

        // GET: api/instructor/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetInstructor(int id)
        {
            var instructor = await _unitOfWork.Instructors.GetAsync(
                i => i.InstructorID == id,
                includeProperties: "User,DocumentFile,CourseInstructors"
            );

            if (instructor == null)
                return NotFound();

            return Ok(instructor);
        }

        // POST: api/instructor
        [HttpPost]
        public async Task<IActionResult> CreateInstructor([FromBody] Instructor instructor)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _unitOfWork.Instructors.AddAsync(instructor);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(GetInstructor), new { id = instructor.InstructorID }, instructor);
        }

        // PUT: api/instructor/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInstructor(int id, [FromBody] Instructor instructor)
        {
            if (id != instructor.InstructorID)
                return BadRequest("Instructor ID mismatch");

            _unitOfWork.Instructors.Update(instructor);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        // DELETE: api/instructor/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInstructor(int id)
        {
            var instructor = await _unitOfWork.Instructors.GetAsync(i => i.InstructorID == id);
            if (instructor == null)
                return NotFound();

            _unitOfWork.Instructors.Delete(instructor);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
