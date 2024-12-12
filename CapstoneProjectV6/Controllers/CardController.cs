using CapstoneProjectV6.Data;
using CapstoneProjectV6.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CapstoneProjectV6.Controllers
{
    public class CardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CardController(ApplicationDbContext context)
        {
            _context = context;
        }


        // Card Create
        public IActionResult Create(int listId)
        {
            ViewBag.ListId = listId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Card card)
        {
            if (ModelState.IsValid)
            {
                // Kart sırasını belirle
                var maxOrder = await _context.Cards
                    .Where(c => c.ListId == card.ListId)
                    .MaxAsync(c => (int?)c.Order) ?? 0;

                card.Order = maxOrder + 1;

                // Yeni kartı ekle
                _context.Cards.Add(card);
                await _context.SaveChangesAsync();

                // Board Details sayfasına yönlendir
                var list = await _context.Lists.FindAsync(card.ListId);
                if (list != null)
                {
                    return RedirectToAction("Details", "Board", new { id = list.BoardId });
                }
            }

            return RedirectToAction("Index", "Board"); // Eğer bir şeyler ters giderse genel sayfaya yönlendirme
        }


        // Card Edit
        public async Task<IActionResult> Edit(int id)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card == null) return NotFound();

            return View(card);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Card card)
        {
            if (id != card.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(card);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Details", "Card", new { id = card.Id });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Cards.Any(c => c.Id == card.Id))
                        return NotFound();
                    else
                        throw;
                }
            }

            return View(card);
        }

        // Card Delete
        public async Task<IActionResult> Delete(int id)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card == null) return NotFound();

            return View(card);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card == null) return NotFound();

            _context.Cards.Remove(card);
            await _context.SaveChangesAsync();

            // İlgili listeye geri yönlendirme
            var list = await _context.Lists.FindAsync(card.ListId);
            if (list != null)
            {
                return RedirectToAction("Details", "Board", new { id = list.BoardId });
            }
            return View(card);
        }


        // Move Card to Another List
        public async Task<IActionResult> Move(int id)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card == null) return NotFound();

            ViewBag.Lists = await _context.Lists.ToListAsync();
            return View(card);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Move(int id, int newListId)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card == null) return NotFound();

            card.ListId = newListId;
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Board", new { id = newListId });
        }

        public async Task<IActionResult> Details(int id)
        {
            var card = await _context.Cards
                .Include(c => c.List) // Listenin bilgilerini de dahil ediyoruz
                    .ThenInclude(l => l.Board) // İlgili Board bilgisine ulaşmak için
                .FirstOrDefaultAsync(c => c.Id == id);

            if (card == null)
            {
                return NotFound();
            }

            return View(card);
        }

    }

}
