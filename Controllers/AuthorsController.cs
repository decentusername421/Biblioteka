using BibliotekaAPI.Data;
using BibliotekaAPI.DTOs;
using BibliotekaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotekaAPI.Controllers
{
    [Route("authors")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthorsController(AppDbContext context)
        {
            _context = context;
        }

        // GET /authors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShowAuthorDto>>> GetAuthors()
        {
            var authors = await _context.Authors.ToListAsync();

            return authors
                .Select(a => new ShowAuthorDto(a))
                .ToList();
        }

        // GET /authors/1
        [HttpGet("{id}")]
        public async Task<ActionResult<ShowAuthorDto>> GetAuthor(string id)
        {
            if (!long.TryParse(id, out long parsedId))
            {
                return NotFound();
            }

            var author = await _context.Authors.FindAsync(parsedId);

            if (author == null)
            {
                return NotFound();
            }

            return new ShowAuthorDto(author);
        }

        // POST /authors
        [HttpPost]
        public async Task<ActionResult<ShowAuthorDto>> PostAuthor(CreateAuthorDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var author = new Author
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName
            };

            _context.Authors.Add(author);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetAuthor),
                new { id = author.Id },
                new ShowAuthorDto(author)
            );
        }

        // PUT /authors/1
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAuthor(string id, CreateAuthorDto dto)
        {
            if (!long.TryParse(id, out long parsedId))
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingAuthor = await _context.Authors.FindAsync(parsedId);

            if (existingAuthor == null)
            {
                return NotFound();
            }

            existingAuthor.FirstName = dto.FirstName;
            existingAuthor.LastName = dto.LastName;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE /authors/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(string id)
        {
            if (!long.TryParse(id, out long parsedId))
            {
                return NotFound();
            }

            var author = await _context.Authors.FindAsync(parsedId);

            if (author == null)
            {
                return NotFound();
            }

            _context.Authors.Remove(author);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}