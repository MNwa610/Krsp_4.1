using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;

namespace TouristGuide.Controllers;

public class CitiesController : Controller
{
    private readonly AppDbContext _context;

    public CitiesController(AppDbContext context)
    {
        _context = context;
    }

    // Главная страница со списком городов + поиск
    public async Task<IActionResult> Index(string search)
    {
        var cities = _context.Cities.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            cities = cities.Where(c => c.Name.Contains(search));
        }

        return View(await cities.ToListAsync());
    }

    // Страница города
    public async Task<IActionResult> Details(int id)
    {
        var city = await _context.Cities
            .Include(c => c.Attractions)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (city == null)
            return NotFound();

        return View(city);
    }
}