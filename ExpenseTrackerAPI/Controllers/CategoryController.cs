
using ExpenseTrackerAPI.DTO;
using ExpenseTrackerAPI.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackerAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryServices _categoryServices;

        public CategoryController(ICategoryServices categoryServices)
        {
            _categoryServices = categoryServices;
        }

        [HttpGet(Name = "GetCategories")]
        public IActionResult GetAll()
        {
            var categories = _categoryServices.GetAll();
            return Ok(categories);
        }

        [HttpGet("{id:guid}", Name = "GetCategoryById")]
        public IActionResult GetById(Guid id)
        {
            var category = _categoryServices.GetById(id);
            if (category == null)
                return NotFound(new { Message = "Category not found." });

            return Ok(category);
        }

        [HttpPost(Name = "CreateCategory")]
        public IActionResult Create([FromBody] CategoryCreateDTO categoryDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var category = _categoryServices.Create(categoryDTO);
            return CreatedAtAction(nameof(GetById), category, categoryDTO);
        }

        [HttpPatch("{id:guid}", Name = "UpdateCategory")]
        public IActionResult Update(Guid id, [FromBody] CategoryUpdateDTO categoryDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                categoryDTO.Id = id;
                var category = _categoryServices.Update(categoryDTO);
                return Ok(category);
            }
            catch (Exception ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        [HttpDelete("{id:guid}", Name = "DeleteCategory")]
        public IActionResult Delete(Guid id)
        {
            try
            {
                _categoryServices.Delete(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
    }
}
