
using ExpenseTrackerAPI.DTO;
using ExpenseTrackerAPI.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserServices _userServices;

        public UserController(IUserServices userServices)
        {
            _userServices = userServices;
        }

        [HttpGet(Name = "GetUsers")]
        public IActionResult GetAll()
        {
            var users = _userServices.GetAll();
            return Ok(users);
        }

        [HttpGet("{id:guid}", Name = "GetUserById")]
        public IActionResult GetById(Guid id)
        {
            var user = _userServices.GetById(id);
            if (user == null)
                return NotFound(new { Message = "User not found" });

            return Ok(user);
        }

        [HttpPost(Name = "CreateUser")]
        public IActionResult Create([FromBody] UserCreateDTO userDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = _userServices.Create(userDTO);
            return CreatedAtAction(nameof(GetById), user, userDTO);
        }

        [HttpPatch("{id:guid}", Name = "UpdateUser")]
        public IActionResult Update(Guid id, [FromBody] UserUpdateDTO userDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                userDTO.Id = id;
                var user = _userServices.Update(userDTO);
                return Ok(user);
            }
            catch (Exception ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        [HttpDelete("{id:guid}", Name = "DeleteUser")]
        public IActionResult Delete(Guid id)
        {
            try
            {
                _userServices.Delete(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
    }
}
