using Microsoft.AspNetCore.Mvc;
using DreamDayWeddingPlanner.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DreamDayWeddingPlanner.Controllers
{
    public class CatalogController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CatalogController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var services = await _context.Services.Include(s => s.Vendor).Include(s => s.ServiceAttributes).ToListAsync();
            return View(services);
        }
    }
} 