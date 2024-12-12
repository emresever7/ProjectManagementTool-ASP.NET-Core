using Microsoft.AspNetCore.Mvc;
using CapstoneProjectV6.Data;
using CapstoneProjectV6.Entity;
using CapstoneProjectV6.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CapstoneProjectV6.Controllers
{
    public class BoardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public BoardController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        //public async Task<IActionResult> Index()
        //{
        //    var userId = _userManager.GetUserId(User);

        //    var boards = await _context.Boards
        //        .Include(b => b.BoardUsers)
        //        .Where(b => b.BoardUsers.Any(bu => bu.UserId == userId))
        //        .ToListAsync();

        //    return View(boards);
        //}

        public async Task<IActionResult> Create(int workspaceId)
        {
            ViewBag.WorkspaceId = workspaceId;
            return View();
            //var workspace = await _context.Workspaces.FindAsync(workspaceId);
            //if (workspace == null)
            //{
            //    return NotFound();
            //}

            //var model = new Board
            //{
            //    WorkspaceId = workspaceId // Workspace ID'yi otomatik olarak atıyoruz.
            //};

            //return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Board board)
        {
            if (ModelState.IsValid)
            {
                var userId = _userManager.GetUserId(User);
                var workspace = await _context.Workspaces.FindAsync(board.WorkspaceId);
                if (workspace == null)
                {
                    return NotFound();
                }

                board.Workspace = workspace;
                board.CreatedAt = DateTime.Now;

                _context.Boards.Add(board);
                await _context.SaveChangesAsync();

                var boardUser = new BoardUser
                {
                    BoardId = board.Id,
                    UserId = userId
                };

                _context.BoardUsers.Add(boardUser);
                await _context.SaveChangesAsync();

                return RedirectToAction("Details", "Workspace", new { id = board.WorkspaceId });
                //var userId = _userManager.GetUserId(User);
                //var workspaceId = _context.Workspaces;

                //board.CreatedAt = DateTime.Now;
                //_context.Boards.Add(board);
                //await _context.SaveChangesAsync();

                //var boardUser = new BoardUser
                //{
                //    BoardId = board.Id,
                //    UserId = userId
                //};

                //_context.BoardUsers.Add(boardUser);
                //await _context.SaveChangesAsync();

                //return RedirectToAction(nameof(Index));
            }

            return View(board);
        }

        // GET: Board/Edit/5
        //public async Task<IActionResult> Edit(int id)
        //{
        //    var board = await _context.Boards
        //        .Include(b => b.Workspace)
        //        .FirstOrDefaultAsync(b => b.Id == id);

        //    if (board == null) return NotFound();

        //    ViewBag.Workspaces = await _context.Workspaces.ToListAsync();
        //    return View(board);
        //}

        public async Task<IActionResult> Edit(int id)
        {
            var board = await _context.Boards.FindAsync(id);
            if (board == null) return NotFound();

            ViewBag.Workspaces = await _context.Workspaces.ToListAsync();
            return View(board);
        }



        // POST: Board/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Board board)
        {
            if (id != board.Id) return NotFound();

            if (ModelState.IsValid)
            {
                if (!_context.Workspaces.Any(w => w.Id == board.WorkspaceId))
                {
                    ModelState.AddModelError("WorkspaceId", "The selected workspace does not exist.");
                    ViewBag.Workspaces = await _context.Workspaces.ToListAsync();
                    return View(board);
                }

                try
                {
                    _context.Update(board);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Boards.Any(b => b.Id == board.Id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction("Details","Board", new {id=board.Id});
            }

            ViewBag.Workspaces = await _context.Workspaces.ToListAsync();
            return View(board);
        }


        // GET: Board/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var board = await _context.Boards
                .Include(b => b.Workspace)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (board == null) return NotFound();

            return View(board);
        }

        // POST: Board/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var board = await _context.Boards.FindAsync(id);
            if (board == null) return NotFound();

            _context.Boards.Remove(board);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Workspace");
        }


        // GET: Board/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var board = await _context.Boards
                .Include(b => b.Lists)
                    .ThenInclude(l => l.Cards)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (board == null) return NotFound();

            return View(board);
        }

        // POST: Board/Details/CreateList
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateList(int boardId, string name)
        {
            var board = await _context.Boards.FindAsync(boardId);
            if (board == null) return NotFound();

            var list = new List
            {
                Name = name,
                BoardId = boardId
            };

            _context.Lists.Add(list);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = boardId });
        }


    }
}
