using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<List<UserDto>>> GetAllUsers()
        {
            try
            {
                var users = await _userService.GetAll();
                var response = new
                {
                    Success = true,
                    Data = users,
                    Message = "Users retrieved successfully."
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                var response = new
                {
                    Success = false,
                    Message = "An error occurred while retrieving data.",
                    Errors = new List<string> { ex.Message }
                };
                return StatusCode(500, response);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUserById(int id)
        {
            try
            {
                var user = await _userService.GetById(id);
                var response = new
                {
                    Success = true,
                    Data = user,
                    Message = "User retrieved successfully."
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                var response = new
                {
                    Success = false,
                    Message = ex.Message,
                    Errors = new List<string> { ex.Message }
                };
                return NotFound(response);
            }
        }

        [HttpPost]
        public async Task<ActionResult> CreateUser([FromBody] CreateUserDto createDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Validation failed.",
                        Errors = errors
                    });
                }

                await _userService.CreateUser(createDTO);
                var response = new
                {
                    Success = true,
                    Message = "User created successfully."
                };
                return Created("", response);
            }
            catch (Exception ex)
            {
                var response = new
                {
                    Success = false,
                    Message = "An error occurred while creating data.",
                    Errors = new List<string> { ex.Message }
                };
                return StatusCode(500, response);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateUser(int id, [FromBody] UpdateUserDto updateDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Validation failed.",
                        Errors = errors
                    });
                }

                updateDTO.Id = id;
                await _userService.UpdateUser(updateDTO);
                var response = new
                {
                    Success = true,
                    Message = "User updated successfully."
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                var response = new
                {
                    Success = false,
                    Message = ex.Message,
                    Errors = new List<string> { ex.Message }
                };
                return NotFound(response);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            try
            {
                await _userService.DeleteUser(id);
                var response = new
                {
                    Success = true,
                    Message = "User deleted successfully."
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                var response = new
                {
                    Success = false,
                    Message = ex.Message,
                    Errors = new List<string> { ex.Message }
                };
                return NotFound(response);
            }
        }
    }
}
