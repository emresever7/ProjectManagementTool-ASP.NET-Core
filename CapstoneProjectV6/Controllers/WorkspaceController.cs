using CapstoneProjectV6.Data;
using CapstoneProjectV6.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CapstoneProjectV6.Controllers
{
    [Authorize]
    public class WorkspaceController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public WorkspaceController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var workspaces = await _context.Workspaces
                .Include(w => w.WorkspaceUsers)
                .Include(w => w.Boards)
                .Where(w => w.WorkspaceUsers.Any(wu => wu.UserId == userId))
                .ToListAsync();

            return View(workspaces);
        }

        // Create: Display the Create form
        public IActionResult Create()
        {
            return View();
        }

        // Create: Handle form submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Workspace workspace)
        {
            if (ModelState.IsValid)
            {
                var userId = _userManager.GetUserId(User); // Giriş yapmış kullanıcının kimliği alınır.

                // Yeni Workspace oluştur.
                workspace.CreatedAt = DateTime.Now;
                _context.Workspaces.Add(workspace);
                await _context.SaveChangesAsync();

                // Workspace'i oluşturan kullanıcıyı WorkspaceUser tablosuna ekle.
                var workspaceUser = new WorkspaceUser
                {
                    WorkspaceId = workspace.Id,
                    UserId = userId
                };


                _context.WorkspaceUsers.Add(workspaceUser);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(workspace);
        }

        // Edit: Display the Edit form
        public async Task<IActionResult> Edit(int id)
        {
            var workspace = await _context.Workspaces.FindAsync(id);
            if (workspace == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (!_context.WorkspaceUsers.Any(wu => wu.WorkspaceId == id && wu.UserId == userId))
                return Forbid();

            return View(workspace);
        }

        // Edit: Handle form submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Workspace workspace)
        {
            if (id != workspace.Id) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (!_context.WorkspaceUsers.Any(wu => wu.WorkspaceId == id && wu.UserId == userId))
                return Forbid();

            if (ModelState.IsValid)
            {
                _context.Workspaces.Update(workspace);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(workspace);
        }

        // Delete: Display the Delete confirmation page
        public async Task<IActionResult> Delete(int id)
        {
            var workspace = await _context.Workspaces.FindAsync(id);
            if (workspace == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (!_context.WorkspaceUsers.Any(wu => wu.WorkspaceId == id && wu.UserId == userId))
                return Forbid();

            return View(workspace);
        }

        // Delete: Handle delete confirmation
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var workspace = await _context.Workspaces.FindAsync(id);
            if (workspace == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (!_context.WorkspaceUsers.Any(wu => wu.WorkspaceId == id && wu.UserId == userId))
                return Forbid();

            _context.Workspaces.Remove(workspace);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id) 
        {
            var workspace = await _context.Workspaces
                .Include(w=>w.Boards)
                .FirstOrDefaultAsync(w=>w.Id == id);

            if (workspace == null)
            {
                return NotFound();
            }

            return View(workspace);
        }

    }
}
