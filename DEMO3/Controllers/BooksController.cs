using DEMO3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace DEMO3.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task<string?> UploadImage(IFormFile imageFile)
        {
            if (imageFile == null) return null;

            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            return uniqueFileName;
        }

        public async Task<IActionResult> Index(int? categoryId)
        {
            // Lấy danh sách chủ đề + số lượng sách
#pragma warning disable CS8604 // Possible null reference argument.
            var categories = _context.Categories
                .Select(c => new
                {
                    c.CategoryId,
                    c.CategoryName,
                    Count = c.Books.Count()
                }).ToList();
#pragma warning restore CS8604 // Possible null reference argument.

            ViewBag.Categories = categories;

            // Lấy danh sách sách
            var books = _context.Books
                .Include(b => b.Category)
                .AsQueryable();

            if (categoryId != null)
            {
                books = books.Where(b => b.CategoryId == categoryId);
            }

            return View(await books.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (book == null) return NotFound();

            return View(book);
        }

        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book, IFormFile ImageFile)
        {
            if (ModelState.IsValid)
            {
                if (ImageFile != null)
                    book.Image = await UploadImage(ImageFile);

                _context.Add(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", book.CategoryId);
            return View(book);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", book.CategoryId);
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book, IFormFile ImageFile)
        {
            if (id != book.Id) return NotFound();

            var existingBook = await _context.Books.AsNoTracking()
                                                   .FirstOrDefaultAsync(b => b.Id == id);

            if (ImageFile != null)
            {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                if (!string.IsNullOrEmpty(existingBook.Image))
                {
                    string oldPath = Path.Combine("wwwroot/images", existingBook.Image);
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }
#pragma warning restore CS8602 // Dereference of a possibly null reference.

                book.Image = await UploadImage(ImageFile);
            }
            else
            {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                book.Image = existingBook.Image;
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            }

            _context.Update(book);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (book == null) return NotFound();

            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);

#pragma warning disable CS8602 // Dereference of a possibly null reference.
            if (!string.IsNullOrEmpty(book.Image))
            {
                string imagePath = Path.Combine("wwwroot/images", book.Image);
                if (System.IO.File.Exists(imagePath))
                    System.IO.File.Delete(imagePath);
            }
#pragma warning restore CS8602 // Dereference of a possibly null reference.

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
