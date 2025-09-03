using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Controllers
{
    public class BooksController : Controller
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Books
        public async Task<IActionResult> Index(string? q, string? status)
        {
            var query = _context.Book.AsQueryable();

            if (!string.IsNullOrEmpty(q))
            {
                var search = q.ToLower();

                query = query.Where(b =>
                    (b.Title ?? "").ToLower().Contains(search) ||
                    (b.Author ?? "").ToLower().Contains(search) ||
                    (b.Genre ?? "").ToLower().Contains(search) ||
                    (b.Tags ?? "").ToLower().Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (status.Equals("available", StringComparison.OrdinalIgnoreCase))
                    query = query.Where(b => !b.IsCheckedOut);
                else if (status.Equals("out", StringComparison.OrdinalIgnoreCase))
                    query = query.Where(b => b.IsCheckedOut);
            }

            var books = await query.OrderBy(b => b.Title).ToListAsync();
            ViewBag.Q = q;
            ViewBag.Status = status;
            return View(books);
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book
                .FirstOrDefaultAsync(m => m.Id == id);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // GET: Books/Create
        public IActionResult Create()
        {
            return View();
        }

        // GET: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (!ModelState.IsValid) return View(book);
            _context.Add(book);
            await _context.SaveChangesAsync();
            TempData["ok"] = "Book created";
            return RedirectToAction(nameof(Index));
        }        
        
        // GET: Books/Edit
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _context.Book.FindAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        // GET: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.Id) return NotFound();
            if (!ModelState.IsValid) return View(book);
            _context.Update(book);
            await _context.SaveChangesAsync();
            TempData["ok"] = "Book updated";
            return RedirectToAction(nameof(Index));
        }

        // GET: Books/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book
                .FirstOrDefaultAsync(m => m.Id == id);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Book.FindAsync(id);
            if (book != null)
            {
                _context.Book.Remove(book);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // POST: /Books/Checkout/5
        [HttpPost]
        public async Task<IActionResult> Checkout(int id, string borrower, int days = 14)
        {
            var book = await _context.Book.FindAsync(id);
            if (book == null) return NotFound();

            book.IsCheckedOut = true;
            book.Borrower = borrower;
            book.DueDate = DateTime.UtcNow.Date.AddDays(days);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // POST: /Books/Checkin/5
        [HttpPost]
        public async Task<IActionResult> Checkin(int id)
        {
            var book = await _context.Book.FindAsync(id);
            if (book == null) return NotFound();

            book.IsCheckedOut = false;
            book.Borrower = null;
            book.DueDate = null;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // POST: /Books/EnrichAi/5  (AI bonus)
        [HttpPost]
        public async Task<IActionResult> EnrichAi(int id)
        {
            var book = await _context.Book.FindAsync(id);
            if (book == null) return NotFound();

            var apiKey = HttpContext.RequestServices.GetService<IConfiguration>()?["OpenAI:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                book.Tags = string.Join(", ",
                    (book.Genre ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2)
                    .Concat(book.Author.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(1))
                );
                if (string.IsNullOrWhiteSpace(book.Summary))
                    book.Summary = $"A book titled \"{book.Title}\" by {book.Author}.";
            }
            else
            {
                book.Summary ??= $"(AI) Summary for \"{book.Title}\" by {book.Author}.";
                book.Tags = $"(AI) {book.Genre ?? "General"}";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    
        private bool BookExists(int id)
        {
            return _context.Book.Any(e => e.Id == id);
        }
    }
}
