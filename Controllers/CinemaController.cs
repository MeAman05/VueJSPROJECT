using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using vuejs.DbEmploies;

namespace vuejs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CinemaController : ControllerBase
    {
        private readonly ApplicationDbContext context;

        public CinemaController(ApplicationDbContext db)
        {
            context = db;
        }

        [HttpGet("get-films")]
        public async Task<IActionResult> GetFilms([FromQuery] string? search)
        {
            IQueryable<Cinema> query = context.Cinemas;

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(q =>
                    q.Name.ToLower().Contains(search.ToLower()));
            }

            var films = await query
                .AsNoTracking()
                .ToListAsync();

            return Ok(films);
        }
        [HttpPost("post-film")]
        public async Task<IActionResult> PostFilm([FromBody] Cinema cinema)
        {
            var film = new Cinema
            {
                Name = cinema.Name,
                Role = cinema.Role,
                Photo = cinema.Photo
            };  

            context.Cinemas.Add(film);
            await context.SaveChangesAsync();

            return Ok();
        }
        [HttpPut("put-film/{id}")]
        public async Task<IActionResult> PutFilm(int id, [FromBody] Cinema cinema)
        {
            var currentfilm = await context.Cinemas.FirstOrDefaultAsync(c => c.Id == id);
            if(currentfilm == null)
            {
                return NotFound();
            }


            currentfilm.Name = cinema.Name;
            currentfilm.Role = cinema.Role;
            currentfilm.Photo = cinema.Photo;

            await context.SaveChangesAsync();

            return Ok();
        }
        [HttpGet("get-film-byid/{id}")]
        public async Task<IActionResult> GetFilmById(int id)
        {
            var currentfilm = await context.Cinemas.FirstOrDefaultAsync(c => c.Id == id);
            if (currentfilm == null)
            {
                return NotFound();
            }

            return Ok(currentfilm);
        }
        [HttpDelete("delete-film/{id}")]
        public async Task<IActionResult> DeleteFilm(int id)
        {
            var currentfilm = await context.Cinemas.FirstOrDefaultAsync(c => c.Id == id);
            if (currentfilm == null)
            {
                return NotFound();
            }

            context.Cinemas.Remove(currentfilm);
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
