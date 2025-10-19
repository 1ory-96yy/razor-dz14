using Microsoft.AspNetCore.Mvc;
using WebApplication9.Models;

namespace WebApplication9.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComputerGamesController : ControllerBase
    {
        private static readonly List<ComputerGame> _games = new()
        {
            new ComputerGame { Id = 1, Name = "Space Adventure", Price = 19.99m, ReleaseDate = new DateTime(2020, 5, 1) },
            new ComputerGame { Id = 2, Name = "Mystery Mansion", Price = 29.99m, ReleaseDate = new DateTime(2021, 10, 15) },
            new ComputerGame { Id = 3, Name = "Racing Pro", Price = 14.99m, ReleaseDate = new DateTime(2019, 3, 20) }
        };

        [HttpGet]
        public ActionResult<IEnumerable<ComputerGame>> GetAll()
        {
            return Ok(_games);
        }

        [HttpGet("{id}")]
        public ActionResult<ComputerGame> GetById(int id)
        {
            var game = _games.FirstOrDefault(g => g.Id == id);
            if (game == null) return NotFound();
            return Ok(game);
        }

        [HttpPost]
        public ActionResult<ComputerGame> Create(ComputerGame game)
        {
            var nextId = _games.Any() ? _games.Max(g => g.Id) + 1 : 1;
            game.Id = nextId;
            _games.Add(game);
            return CreatedAtAction(nameof(GetById), new { id = game.Id }, game);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, ComputerGame updated)
        {
            var game = _games.FirstOrDefault(g => g.Id == id);
            if (game == null) return NotFound();

            game.Name = updated.Name;
            game.Price = updated.Price;
            game.ReleaseDate = updated.ReleaseDate;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var game = _games.FirstOrDefault(g => g.Id == id);
            if (game == null) return NotFound();
            _games.Remove(game);
            return NoContent();
        }
    }
}
