using LibraryManagementSystemTask.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemTask.Controllers
{
        [Route("api/[controller]")]
        [ApiController]
        public class BooksController : ControllerBase
        {
            private readonly LibraryContext _context;
            public BooksController(LibraryContext context) => _context = context;

            [HttpGet]
            public async Task<IActionResult> GetBooks() => Ok(await _context.Books.ToListAsync());

            [HttpGet("{id}")]
            public async Task<IActionResult> GetBook(int id)
            {
                var book = await _context.Books.FindAsync(id);
                if (book == null) return NotFound();
                return Ok(book);
            }

            [HttpPost]
            public async Task<IActionResult> AddBook(Book book)
            {
                _context.Books.Add(book);
                await _context.SaveChangesAsync();
                return Ok(book);
            }

            [HttpPut("{id}")]
            public async Task<IActionResult> UpdateBook(int id, Book book)
            {
                var existing = await _context.Books.FindAsync(id);
                if (existing == null) return NotFound();
                existing.Title = book.Title;
                existing.Author = book.Author;
                existing.Genre = book.Genre;
                existing.ISBN = book.ISBN;
                existing.Quantity = book.Quantity;
                await _context.SaveChangesAsync();
                return Ok(existing);
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteBook(int id)
            {
                var book = await _context.Books.FindAsync(id);
                if (book == null) return NotFound();
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                return Ok();
            }
        }

    }
