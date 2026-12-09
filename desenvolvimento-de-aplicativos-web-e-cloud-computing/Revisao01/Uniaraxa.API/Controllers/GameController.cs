using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Service.Exceptions;
using Uniaraxa.Service.Services;

namespace Uniaraxa.API.Controllers
{
    [ApiController]
    [Route("api/games")]
    public class GameController : ControllerBase
    {
        private readonly IGameService _gameService;

        public GameController(IGameService gameService)
        {
            _gameService = gameService;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_gameService.GetAll());

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            try
            {
                return Ok(_gameService.GetById(id));
            }
            catch (NotFoundException exception)
            {
                return NotFound(exception.Message);
            }
        }

        [HttpPost]
        public IActionResult Add([FromBody] Game game)
        {
            try
            {
                var createdGame = _gameService.Add(game);
                return CreatedAtAction(nameof(GetById), new { id = createdGame.Id }, createdGame);
            }
            catch (BusinessRuleException exception)
            {
                return Conflict(exception.Message);
            }
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] Game game)
        {
            try
            {
                return Ok(_gameService.Update(id, game));
            }
            catch (NotFoundException exception)
            {
                return NotFound(exception.Message);
            }
            catch (BusinessRuleException exception)
            {
                return Conflict(exception.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _gameService.Delete(id);
                return NoContent();
            }
            catch (NotFoundException exception)
            {
                return NotFound(exception.Message);
            }
        }

        [HttpGet("genre/{genre}")]
        public IActionResult GetByGenre(string genre) => Ok(_gameService.GetByGenre(genre));

        [HttpGet("active")]
        public IActionResult GetActive() => Ok(_gameService.GetActive());

        [HttpGet("price")]
        public IActionResult GetByPriceRange([FromQuery] decimal minimumPrice, [FromQuery] decimal maximumPrice)
        {
            try
            {
                return Ok(_gameService.GetByPriceRange(minimumPrice, maximumPrice));
            }
            catch (BusinessRuleException exception)
            {
                return BadRequest(exception.Message);
            }
        }
    }
}
