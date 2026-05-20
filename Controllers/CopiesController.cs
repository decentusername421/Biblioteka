using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotekaAPI.Data;
using BibliotekaAPI.Models;
using BibliotekaAPI.DTOs;

namespace BibliotekaAPI.Controllers
{
    [Route("copies")]
    [ApiController]
    public class CopiesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CopiesController(AppDbContext context)
        {
            _context = context;
        }

        // GET /copies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Copy>>> GetCopies()
        {
            return await _context.Copies.ToListAsync();
        }

        // GET /copies/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Copy>> GetCopy(long id)
        {
            var copy = await _context.Copies.FindAsync(id);

            if (copy == null)
            {
                return NotFound();
            }

            return copy;
        }

        // POST /copies
        [HttpPost]
        public async Task<ActionResult<Copy>> PostCopy(CreateCopyDto dto)
        {
            var book = await _context.Books.FindAsync(dto.BookId);

            if (book == null)
            {
                return BadRequest("Book does not exist");
            }

            var copy = new Copy
            {
                BookId = dto.BookId
            };

            _context.Copies.Add(copy);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCopy), new { id = copy.Id }, copy);
        }

        // PUT /copies/1
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCopy(long id, CreateCopyDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            var copy = await _context.Copies.FindAsync(id);

            if (copy == null)
            {
                return NotFound();
            }

            copy.BookId = dto.BookId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE /copies/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCopy(long id)
        {
            var copy = await _context.Copies.FindAsync(id);

            if (copy == null)
            {
                return NotFound();
            }

            _context.Copies.Remove(copy);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}