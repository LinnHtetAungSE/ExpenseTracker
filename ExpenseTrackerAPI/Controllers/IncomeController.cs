using ExpenseTrackerAPI.DTO;
using ExpenseTrackerAPI.IServices;
using ExpenseTrackerAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackerAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class IncomeController : ControllerBase
    {
        private readonly IIncomeServices _incomeServices;
        
        public IncomeController(IIncomeServices incomeServices)
        {
            _incomeServices = incomeServices;
        }

        [HttpGet(Name = "GetIncomes")]
        public IActionResult GetAll()
        {
            var incomes = _incomeServices.GetAll();
            return Ok(incomes);
        }

        [HttpGet("{id:guid}", Name = "GetIncomeById")]
        public IActionResult GetById(Guid id)
        {
            var income = _incomeServices.GetById(id);
            if (income == null)
                return NotFound(new { Message = "Income not found." });

            return Ok(income);
        }

        [HttpPost(Name = "CreateIncome")]
        public IActionResult Create([FromBody] IncomeCreateDTO incomeDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var income = _incomeServices.Create(incomeDTO);
            return CreatedAtAction(nameof(GetById), income, incomeDTO);
        }

        [HttpPatch("{id:guid}", Name = "UpdateIncome")]
        public IActionResult Update(Guid id, [FromBody] IncomeUpdateDTO incomeDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                incomeDTO.Id = id;
                var income = _incomeServices.Update(incomeDTO);
                return Ok(income);
            }
            catch (Exception ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        [HttpDelete("{id:guid}", Name = "DeleteIncome")]
        public IActionResult Delete(Guid id)
        {
            try
            {
                _incomeServices.Delete(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
    }
}
