using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TechJobs.Domain.Entities;
using TechJobs.Infrastructure.UnitOfWork;

namespace TechJobs.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseCategoryController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CourseCategoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/coursecategory
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _unitOfWork.CourseCategories.GetAllAsync(includeProperties: "Courses");
            return Ok(categories);
        }

        // GET: api/coursecategory/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _unitOfWork.CourseCategories.GetAsync(
                c => c.CourseCategoryID == id,
                includeProperties: "Courses"
            );

            if (category == null)
                return NotFound();

            return Ok(category);
        }

        // POST: api/coursecategory
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CourseCategory category)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _unitOfWork.CourseCategories.AddAsync(category);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(GetById), new { id = category.CourseCategoryID }, category);
        }

        // PUT: api/coursecategory/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CourseCategory category)
        {
            if (id != category.CourseCategoryID)
                return BadRequest("ID mismatch");

            _unitOfWork.CourseCategories.Update(category);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        // DELETE: api/coursecategory/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _unitOfWork.CourseCategories.GetAsync(c => c.CourseCategoryID == id);
            if (category == null)
                return NotFound();

            _unitOfWork.CourseCategories.Delete(category);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
