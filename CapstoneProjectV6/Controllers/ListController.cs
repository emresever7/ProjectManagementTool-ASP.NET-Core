using CapstoneProjectV6.Data;
using CapstoneProjectV6.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CapstoneProjectV6.Controllers
{
    public class ListController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ListController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Create: Render Create Form
        public IActionResult Create(int boardId)
        {
            ViewBag.BoardId = boardId;
            return View();
        }

        // Create: Handle Form Submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(List list)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Order'ı otomatik belirle
                    var existingLists = await _context.Lists
                        .Where(l => l.BoardId == list.BoardId)
                        .OrderBy(l => l.Order)
                        .ToListAsync();

                    list.Order = existingLists.Count > 0 ? existingLists.Max(l => l.Order) + 1 : 1;

                    _context.Lists.Add(list);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Details", "Board", new { id = list.BoardId });
                }
                catch (Exception ex)
                {
                    // Hataları loglama veya kullanıcıya bildirme
                    ModelState.AddModelError("", "An error occurred while creating the list: " + ex.Message);
                }
            }

            // Hata durumunda tekrar Board Details View'ına dönmek için:
            ViewBag.BoardId = list.BoardId;
            return View(list);
        }

        // Edit: Render Edit Form
        public async Task<IActionResult> Edit(int id)
        {
            var list = await _context.Lists.FindAsync(id);
            if (list == null) return NotFound();

            return View(list);
        }

        // Edit: Handle Form Submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, List list)
        {
            if (id != list.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(list);
                await _context.SaveChangesAsync();
                return RedirectToAction("Details", "Board", new { id = list.BoardId });
            }

            return View(list);
        }

        // Delete: Render Delete Confirmation Page
        public async Task<IActionResult> Delete(int id)
        {
            var list = await _context.Lists
                .Include(l => l.Board)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (list == null) return NotFound();

            return View(list);
        }

        // Delete: Handle Delete Confirmation
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var list = await _context.Lists.FindAsync(id);
            if (list == null) return NotFound();

            _context.Lists.Remove(list);
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", "Board", new { id = list.BoardId });
        }
    }
}
