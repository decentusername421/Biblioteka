using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotekaAPI.Data;
using BibliotekaAPI.Models;
using BibliotekaAPI.DTOs;

namespace BibliotekaAPI.Controllers
{
    [Route("books")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }

        // GET /books
        // GET /books?authorId=1
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShowBookDto>>> GetBooks([FromQuery] long? authorId)
        {
            var query = _context.Books
                .Include(b => b.Author)
                .AsQueryable();

            if (authorId.HasValue)
            {
                query = query.Where(b => b.AuthorId == authorId.Value);
            }

            var books = await query.ToListAsync();

            return books.Select(b => new ShowBookDto(b)).ToList();
        }

        // GET /books/1
        [HttpGet("{id}")]
        public async Task<ActionResult<ShowBookDto>> GetBook(string id)
        {
            if (!long.TryParse(id, out long parsedId))
            {
                return NotFound();
            }

            var book = await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == parsedId);

            if (book == null)
            {
                return NotFound();
            }

            return new ShowBookDto(book);
        }

        // POST /books
        [HttpPost]
        public async Task<ActionResult<ShowBookDto>> PostBook(CreateBookDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var author = await _context.Authors.FindAsync(dto.AuthorId);

            if (author == null)
            {
                return BadRequest();
            }

            var book = new Book
            {
                Title = dto.Title,
                Year = dto.Year,
                AuthorId = dto.AuthorId
            };

            _context.Books.Add(book);

            await _context.SaveChangesAsync();

            book.Author = author;

            return CreatedAtAction(
                nameof(GetBook),
                new { id = book.Id },
                new ShowBookDto(book)
            );
        }

        //PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBook(string id, CreateBookDto dto)
        {
            if (!long.TryParse(id, out long parsedId))
            {
                return NotFound();
            }

            var existingBook = await _context.Books.FindAsync(parsedId);

            if (existingBook == null)
            {
                return NotFound();
            }

            var author = await _context.Authors.FindAsync(dto.AuthorId);

            if (author == null)
            {
                return BadRequest();
            }

            existingBook.Title = dto.Title;
            existingBook.Year = dto.Year;
            existingBook.AuthorId = dto.AuthorId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE /books/1
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(string id)
        {
            if (!long.TryParse(id, out long parsedId))
            {
                return NotFound();
            }

            var book = await _context.Books.FindAsync(parsedId);

            if (book == null)
            {
                return NotFound();
            }

            _context.Books.Remove(book);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}