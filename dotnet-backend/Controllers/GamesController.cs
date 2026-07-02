using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GamesController : ControllerBase
    {
        private readonly IGameService _gameService;

        public GamesController(IGameService gameService)
        {
            _gameService = gameService;
        }

        [HttpGet]
        public async Task<ActionResult<List<GameDTO>>> GetAllGames()
        {
            try
            {
                var games = await _gameService.GetAll();
                var response = new
                {
                    Success = true,
                    Data = games,
                    Message = "Games retrieved successfully."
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
        public async Task<ActionResult<GameDTO>> GetGameById(int id)
        {
            try
            {
                var game = await _gameService.GetById(id);
                var response = new
                {
                    Success = true,
                    Data = game,
                    Message = "Game retrieved successfully."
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
        public async Task<ActionResult<GameDTO>> CreateGame([FromBody] CreateGameDTO createDTO)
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

                await _gameService.CreateGame(createDTO);
                var response = new
                {
                    Success = true,
                    Message = "Game created successfully."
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
        public async Task<ActionResult<GameDTO>> UpdateGame(int id, [FromBody] UpdateGameDTO updateDTO)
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
                await _gameService.UpdateGame(updateDTO);
                var response = new
                {
                    Success = true,
                    Message = "Game updated successfully."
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
        public async Task<ActionResult> DeleteGame(int id)
        {
            try
            {
                await _gameService.DeleteGame(id);
                var response = new
                {
                    Success = true,
                    Message = "Game deleted successfully."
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
