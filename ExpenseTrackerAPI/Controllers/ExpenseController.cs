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
    public class ExpenseController : ControllerBase
    {
        private readonly IExpenseServices _expenseServices;

        public ExpenseController(IExpenseServices expenseServices)
        {
            _expenseServices = expenseServices;
        }

        [HttpGet(Name = "GetExpenses")]
        public IActionResult GetAll()
        {
            var expenses = _expenseServices.GetAll();
            return Ok(expenses);
        }

        [HttpGet("{id:guid}", Name = "GetExpenseById")]
        public IActionResult GetById(Guid id)
        {
            var expense = _expenseServices.GetById(id);
            if (expense == null)
                return NotFound(new { Message = "Expense not found." });
            return Ok(expense);
        }

        [HttpPost(Name = "CreateExpense")]
        public IActionResult Create([FromBody] ExpenseCreateDTO expenseDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var expense = _expenseServices.Create(expenseDTO);
            return CreatedAtAction(nameof(GetById), expense, expenseDTO);
        }

        [HttpPatch("{id:guid}", Name = "UpdateExpense")]
        public IActionResult Update(Guid id, [FromBody] ExpenseUpdateDTO expenseDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                expenseDTO.Id = id;
                var expense = _expenseServices.Update(expenseDTO);
                return Ok(expense);
            }
            catch (Exception ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        [HttpDelete("{id:guid}", Name = "DeleteExpense")]
        public IActionResult Delete(Guid id)
        {
            try
            {
                _expenseServices.Delete(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
    }
}
