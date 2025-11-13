using LibraryManagementSystemTask.Models;   
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowingsController : ControllerBase
    {
        private readonly LibraryContext _context;

        public BorrowingsController(LibraryContext context)
        {
            _context = context;
        }

        [HttpPost("borrow")]
        public async Task<IActionResult> BorrowBook([FromBody] Borrowing borrowing)
        {
           
            var book = await _context.Books.FindAsync(borrowing.BookId);
            if (book == null || book.Quantity <= 0)
                return BadRequest("Book not available.");

            var borrower = await _context.Borrowers.FindAsync(borrowing.BorrowerId);
            if (borrower == null)
                return BadRequest("Borrower not found.");

            book.Quantity--;

            borrowing.BorrowDate = DateTime.Now;
            borrowing.DueDate = DateTime.Now.AddDays(14);
            borrowing.ReturnDate = null;

           
            _context.Borrowings.Add(borrowing);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Book borrowed successfully.",
                borrowing
            });
        }

        
        [HttpPost("return/{id}")]
        public async Task<IActionResult> ReturnBook(int id)
        {
            var borrowing = await _context.Borrowings.FindAsync(id);
            if (borrowing == null)
                return NotFound("Borrowing record not found.");

            if (borrowing.ReturnDate != null)
                return BadRequest("This book is already returned.");

            borrowing.ReturnDate = DateTime.Now;

     
            var book = await _context.Books.FindAsync(borrowing.BookId);
            if (book != null)
                book.Quantity++;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Book returned successfully.",
                borrowing
            });
        }
        [HttpGet]
        public async Task<IActionResult> GetAllBorrowings()
        {
            var borrowings = await _context.Borrowings
                .Include(b => b.Book)
                .Include(b => b.Borrower)
                .ToListAsync();

            return Ok(borrowings);
        }
    }
}
