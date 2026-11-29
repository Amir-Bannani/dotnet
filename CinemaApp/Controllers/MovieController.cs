using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CinemaApp.Data;
using CinemaApp.Models;
using CinemaApp.Models.ViewModels;

namespace CinemaApp.Controllers;

public class MovieController : Controller
{
    private readonly ApplicationDbContext _db;

    public MovieController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: /Movie/Index (avec tri dynamique et pagination)
    public async Task<IActionResult> Index(string sortOrder, int? page, int pageSize = 5)
    {
        ViewData["CurrentSort"] = sortOrder;
        ViewData["NameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
        ViewData["GenreSortParm"] = sortOrder == "genre_asc" ? "genre_desc" : "genre_asc";

        var moviesQuery = _db.Movies
            .Include(m => m.Genre)
            .AsNoTracking();

        moviesQuery = sortOrder switch
        {
            "name_desc" => moviesQuery.OrderByDescending(m => m.Name),
            "genre_asc" => moviesQuery.OrderBy(m => m.Genre!.Name),
            "genre_desc" => moviesQuery.OrderByDescending(m => m.Genre!.Name),
            _ => moviesQuery.OrderBy(m => m.Name)
        };

        int pageNumber = page ?? 1;
        int totalItems = await moviesQuery.CountAsync();
        int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
        pageNumber = Math.Max(1, Math.Min(pageNumber, Math.Max(1, totalPages)));

        var items = await moviesQuery
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.PageNumber = pageNumber;
        ViewBag.TotalPages = totalPages;
        ViewBag.HasPreviousPage = pageNumber > 1;
        ViewBag.HasNextPage = pageNumber < totalPages;
        ViewBag.PageSize = pageSize;

        return View(items);
    }

    // GET: /Movie/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var movie = await _db.Movies
            .Include(m => m.Genre)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null) return NotFound();

        return View(movie);
    }

    // GET: /Movie/Create
    public async Task<IActionResult> Create()
    {
        ViewBag.GenreId = new SelectList(await _db.Genres.AsNoTracking().ToListAsync(), "Id", "Name");
        return View();
    }

    // POST: /Movie/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,GenreId,IsAvailable")] Movie movie)
    {
        if (ModelState.IsValid)
        {
            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.GenreId = new SelectList(await _db.Genres.AsNoTracking().ToListAsync(), "Id", "Name", movie.GenreId);
        return View(movie);
    }

    // GET: /Movie/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var movie = await _db.Movies.FindAsync(id);
        if (movie == null) return NotFound();

        ViewBag.GenreId = new SelectList(await _db.Genres.AsNoTracking().ToListAsync(), "Id", "Name", movie.GenreId);
        return View(movie);
    }

    // POST: /Movie/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId,IsAvailable")] Movie movie)
    {
        if (id != movie.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _db.Update(movie);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _db.Movies.AnyAsync(e => e.Id == movie.Id))
                    return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        ViewBag.GenreId = new SelectList(await _db.Genres.AsNoTracking().ToListAsync(), "Id", "Name", movie.GenreId);
        return View(movie);
    }

    // GET: /Movie/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var movie = await _db.Movies
            .Include(m => m.Genre)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null) return NotFound();

        return View(movie);
    }

    // POST: /Movie/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _db.Movies.FindAsync(id);
        if (movie != null)
        {
            _db.Movies.Remove(movie);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    // Action ByRelease (avec routage par attribut et contraintes regex/range)
    [Route("Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")]
    public IActionResult ByRelease(int year, int? month)
    {
        return Content($"Films sortis en : Année = {year}, Mois = {(month.HasValue ? month.Value.ToString() : "Tous les mois")}");
    }

    // Démonstration ViewModel (TP1 Question 5)
    public async Task<IActionResult> MovieCustomers(int id)
    {
        var movie = await _db.Movies.Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null) return NotFound();

        var viewModel = new MovieCustomerViewModel
        {
            Movie = movie,
            Customers = new List<Customer>
            {
                new Customer { Id = 1, Name = "Alice Martin" },
                new Customer { Id = 2, Name = "Bob Dupont" },
                new Customer { Id = 3, Name = "Charlie Benali" }
            }
        };

        return View(viewModel);
    }

    // Récupération d'un client par son ID (TP1 Question 6)
    public IActionResult CustomerDetails(int id)
    {
        var customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Alice Martin" },
            new Customer { Id = 2, Name = "Bob Dupont" },
            new Customer { Id = 3, Name = "Charlie Benali" }
        };

        var customer = customers.FirstOrDefault(c => c.Id == id);
        if (customer == null)
        {
            return Content("Client introuvable");
        }

        return Content($"Client trouvé : {customer.Name} (ID: {customer.Id})");
    }
}
