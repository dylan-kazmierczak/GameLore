using GameLore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameLore.Controllers
{
    public class ArticlesController : Controller
    {
        private readonly GameLoreContext _context;

        public ArticlesController(GameLoreContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Details(int id)
        {
            var article = await _context.Articles
                .Include(a => a.Category)
                .Include(a => a.History)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (article == null) return NotFound();
            return View(article);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null) return NotFound();

            ViewBag.Categories = await _context.Categories.AsNoTracking().ToListAsync();
            return View(article);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Article model)
        {
            // Remove ModelState entries for nested Category keys (e.g. Category.Name) and Author
            var keysToRemove = ModelState.Keys.Where(k => k != null && (k.StartsWith("Category") || k == "Author")).ToList();
            foreach (var k in keysToRemove) ModelState.Remove(k);

            // Ensure Author has a value
            if (string.IsNullOrWhiteSpace(model.Author)) model.Author = "Admin";

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _context.Categories.AsNoTracking().ToListAsync();
                return View(model);
            }

            var existing = await _context.Articles.FindAsync(model.Id);
            if (existing == null) return NotFound();

            existing.Title = model.Title;
            existing.Content = model.Content;
            existing.CategoryId = model.CategoryId;
            existing.Updated = System.DateTime.UtcNow;

            // Add history using navigation so EF will save in the same SaveChanges call
            _context.EditHistories.Add(new EditHistory { Article = existing, Date = System.DateTime.UtcNow, Editor = model.Author ?? "Admin", Note = "Updated via MVC edit" });

            try
            {
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Article saved.";
                return RedirectToAction(nameof(Details), new { id = existing.Id });
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while saving. " + ex.Message);
                ViewBag.Categories = await _context.Categories.AsNoTracking().ToListAsync();
                return View(model);
            }
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _context.Categories.AsNoTracking().ToListAsync();
            return View(new Article());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Article model)
        {
            // Remove ModelState entries for nested Category keys (e.g. Category.Name) and Author
            var keysToRemove = ModelState.Keys.Where(k => k != null && (k.StartsWith("Category") || k == "Author")).ToList();
            foreach (var k in keysToRemove) ModelState.Remove(k);

            // Provide default author if not supplied
            if (string.IsNullOrWhiteSpace(model.Author)) model.Author = "Admin";

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _context.Categories.AsNoTracking().ToListAsync();
                return View(model);
            }

            model.Created = System.DateTime.UtcNow;
            model.Updated = model.Created;

            // Add article and history (link by navigation so both saved in one transaction)
            _context.Articles.Add(model);
            _context.EditHistories.Add(new EditHistory { Article = model, Date = System.DateTime.UtcNow, Editor = model.Author ?? "Admin", Note = "Initial creation" });

            try
            {
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Article created.";
                return RedirectToAction(nameof(Details), new { id = model.Id });
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while creating the article. " + ex.Message);
                ViewBag.Categories = await _context.Categories.AsNoTracking().ToListAsync();
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> CreateTest()
        {
            try
            {
                // Ensure at least one category exists
                var catId = await _context.Categories.Select(c => c.Id).FirstOrDefaultAsync();
                if (catId == 0)
                {
                    var cat = new Category { Name = "Diagnostic Category" };
                    _context.Categories.Add(cat);
                    await _context.SaveChangesAsync();
                    catId = cat.Id;
                }

                var article = new Article
                {
                    Title = "Diagnostic Article " + System.DateTime.UtcNow.ToString("s"),
                    Content = "Created by diagnostic endpoint",
                    CategoryId = catId,
                    Created = System.DateTime.UtcNow,
                    Updated = System.DateTime.UtcNow,
                    Author = "Diag"
                };

                _context.Articles.Add(article);
                await _context.SaveChangesAsync();

                return Content($"OK: created article id={article.Id}");
            }
            catch (System.Exception ex)
            {
                return Content("ERROR: " + ex.ToString());
            }
        }
    }
}
