using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TechJobs.Domain.Entities;
using TechJobs.Infrastructure.UnitOfWork;

namespace TechJobs.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseTypeController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CourseTypeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/coursetype
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var types = await _unitOfWork.CourseTypes.GetAllAsync(includeProperties: "Courses");
            return Ok(types);
        }

        // GET: api/coursetype/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var type = await _unitOfWork.CourseTypes.GetAsync(
                ct => ct.CourseTypeID == id,
                includeProperties: "Courses"
            );

            if (type == null)
                return NotFound();

            return Ok(type);
        }

        // POST: api/coursetype
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CourseType courseType)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _unitOfWork.CourseTypes.AddAsync(courseType);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(GetById), new { id = courseType.CourseTypeID }, courseType);
        }

        // PUT: api/coursetype/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CourseType courseType)
        {
            if (id != courseType.CourseTypeID)
                return BadRequest("ID mismatch");

            _unitOfWork.CourseTypes.Update(courseType);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        // DELETE: api/coursetype/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var type = await _unitOfWork.CourseTypes.GetAsync(ct => ct.CourseTypeID == id);
            if (type == null)
                return NotFound();

            _unitOfWork.CourseTypes.Delete(type);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
