using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace BeFit.Controllers
{
    [Authorize] // Dostęp tylko dla zalogowanych
    public class TrainingSessionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TrainingSessionsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: TrainingSessions
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // Wyświetla tylko sesje zalogowanego użytkownika
            return View(await _context.TrainingSessions
                .Where(t => t.UserId == user.Id)
                .ToListAsync());
        }

        // GET: TrainingSessions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var trainingSession = await _context.TrainingSessions
                .FirstOrDefaultAsync(m => m.Id == id);

            if (trainingSession == null) return NotFound();

            // Zabezpieczenie: sprawdź czy to sesja tego użytkownika
            var user = await _userManager.GetUserAsync(User);
            if (trainingSession.UserId != user.Id) return Forbid();

            return View(trainingSession);
        }

        // GET: TrainingSessions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TrainingSessions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,StartTime,EndTime")] TrainingSession trainingSession)
        {
            // TO JEST KLUCZOWE: Przypisujemy ID zalogowanego użytkownika
            trainingSession.UserId = _userManager.GetUserId(User);

            // TO TEŻ WAŻNE: Mówimy walidatorowi "Ignoruj brak User i UserId w formularzu, my to ogarnęliśmy"
            ModelState.Remove("User");
            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                _context.Add(trainingSession);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(trainingSession);
        }

        // GET: TrainingSessions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var trainingSession = await _context.TrainingSessions.FindAsync(id);
            if (trainingSession == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (trainingSession.UserId != user.Id) return Forbid();

            return View(trainingSession);
        }

        // POST: TrainingSessions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StartTime,EndTime,UserId")] TrainingSession trainingSession)
        {
            if (id != trainingSession.Id) return NotFound();

            // Upewnij się, że użytkownik nie podmienił swojego ID
            var userId = _userManager.GetUserId(User);
            if (trainingSession.UserId != userId) return Forbid();

            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(trainingSession);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TrainingSessionExists(trainingSession.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(trainingSession);
        }

        // GET: TrainingSessions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var trainingSession = await _context.TrainingSessions
                .FirstOrDefaultAsync(m => m.Id == id);

            if (trainingSession == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (trainingSession.UserId != user.Id) return Forbid();

            return View(trainingSession);
        }

        // POST: TrainingSessions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var trainingSession = await _context.TrainingSessions.FindAsync(id);
            if (trainingSession != null)
            {
                // Sprawdzenie własności przy usuwaniu
                var userId = _userManager.GetUserId(User);
                if (trainingSession.UserId == userId)
                {
                    _context.TrainingSessions.Remove(trainingSession);
                    await _context.SaveChangesAsync();
                }
            }
            return RedirectToAction(nameof(Index));
        }

        private bool TrainingSessionExists(int id)
        {
            return _context.TrainingSessions.Any(e => e.Id == id);
        }
    }
}