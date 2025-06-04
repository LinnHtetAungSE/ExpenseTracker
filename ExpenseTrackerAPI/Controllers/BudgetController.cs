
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
    public class BudgetController : ControllerBase
    {
        private readonly IBudgetServices _budgetServices;

        public BudgetController(IBudgetServices budgetServices)
        {
            _budgetServices = budgetServices;
        }

        [HttpGet(Name = "GetBudgets")]
        public IActionResult GetAll()
        {
            var budgets = _budgetServices.GetAll();
            return Ok(budgets);
        }

        [HttpGet("{id:guid}", Name = "GetBudgetById")]
        public IActionResult GetById(Guid id)
        {
            var budget = _budgetServices.GetById(id);
            if (budget == null)
                return NotFound(new { Message = "Budget is not found." });

            return Ok(budget);
        }

        [HttpPost(Name = "CreateBudget")]
        public IActionResult Create([FromBody] BudgetCreateDTO budgetDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var budget = _budgetServices.Create(budgetDTO);
            return CreatedAtAction(nameof(GetById), budget, budgetDTO);
        }

        [HttpPatch("{id:guid}", Name = "UpdateBudget")]
        public IActionResult Update(Guid id, [FromBody] BudgetUpdateDTO budgetDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                budgetDTO.Id = id;
                var budget = _budgetServices.Update(budgetDTO);
                return Ok(budget);
            }
            catch (Exception ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        [HttpDelete("{id:guid}", Name = "DeleteBudget")]
        public IActionResult Delete(Guid id)
        {
            try
            {
                _budgetServices.Delete(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
    }
}
