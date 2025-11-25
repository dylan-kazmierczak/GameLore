using System.Diagnostics;
using GameLore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameLore.Controllers
{
    public class HomeController : Controller
    {
        private readonly GameLoreContext _context;

        public HomeController(GameLoreContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string q, int page = 1)
        {
            const int pageSize = 5;
            if (page < 1) page = 1;

            var query = _context.Articles.Include(a => a.Category).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(a => a.Title.Contains(q) || a.Content.Contains(q));
            }

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            if (totalPages == 0) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var articles = await query
                .OrderByDescending(a => a.Updated)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalCount = totalCount;
            ViewBag.Query = q;

            return View(articles);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
