using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVCSample.Models;
using MVCSample.Data;
using Microsoft.EntityFrameworkCore;

namespace MVCSample.Controllers;

public class BookController : Controller
{
    private BooksDbContext _database;
    public BookController(BooksDbContext booksDbContext)
    {
        _database = booksDbContext;
    }


    public async Task<IActionResult> Index()
    {
        var books = await _database.Books.AsNoTracking().ToListAsync();
        return View(books);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();
        var book = await _database.Books.AsNoTracking().FirstOrDefaultAsync(b => b.id == id);
        if (book == null)
            return NotFound();
        return View(book);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BooksEntity book)
    {
        if (ModelState.IsValid)
        {
            _database.Books.Add(book);
            await _database.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        return View(book);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();
        var book = await _database.Books.FindAsync(id);
        if (book == null)
            return NotFound();
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BooksEntity book)
    {
        if (id != book.id)
            return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                _database.Update(book);
                await _database.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookExists(book.id))
                    return NotFound();
                else
                    throw;
            }
        }
        return View(book);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();
        var book = await _database.Books.AsNoTracking().FirstOrDefaultAsync(b => b.id == id);
        if (book == null)
            return NotFound();
        return View(book);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await _database.Books.FindAsync(id);
        if (book != null)
        {
            _database.Books.Remove(book);
            await _database.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }

    private bool BookExists(int id)
    {
        return _database.Books.Any(e => e.id == id);
    }
}