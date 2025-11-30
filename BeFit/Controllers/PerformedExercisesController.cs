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
    [Authorize] // Zabezpieczenie kontrolera
    public class PerformedExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PerformedExercisesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: PerformedExercises
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // Pokazuj tylko ćwiczenia z sesji należących do tego użytkownika
            var applicationDbContext = _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .Where(p => p.TrainingSession.UserId == user.Id);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: PerformedExercises/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var performedExercise = await _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (performedExercise == null) return NotFound();

            // Weryfikacja właściciela
            var userId = _userManager.GetUserId(User);
            if (performedExercise.TrainingSession.UserId != userId) return Forbid();

            return View(performedExercise);
        }

        // GET: PerformedExercises/Create
        public IActionResult Create()
        {
            var userId = _userManager.GetUserId(User);

            // Poprawione listy rozwijane - wyświetlają "Name" zamiast "Id"
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name");

            // Lista sesji ograniczona tylko do sesji tego użytkownika
            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions.Where(t => t.UserId == userId), "Id", "StartTime");

            return View();
        }

        // POST: PerformedExercises/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ExerciseTypeId,TrainingSessionId,Load,SeriesCount,RepsPerSeries")] PerformedExercise performedExercise)
        {
            // Sprawdź czy użytkownik próbuje dodać ćwiczenie do cudzej sesji
            var session = await _context.TrainingSessions.FindAsync(performedExercise.TrainingSessionId);
            var userId = _userManager.GetUserId(User);

            if (session == null || session.UserId != userId)
            {
                return Forbid();
            }

            ModelState.Remove("ExerciseType");
            ModelState.Remove("TrainingSession");

            if (ModelState.IsValid)
            {
                _context.Add(performedExercise);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // W razie błędu przywracamy listy (ponownie z "Name")
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", performedExercise.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions.Where(t => t.UserId == userId), "Id", "StartTime", performedExercise.TrainingSessionId);
            return View(performedExercise);
        }

        // GET: PerformedExercises/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var performedExercise = await _context.PerformedExercises
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (performedExercise == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (performedExercise.TrainingSession.UserId != userId) return Forbid();

            // Poprawione listy przy edycji
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", performedExercise.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions.Where(t => t.UserId == userId), "Id", "StartTime", performedExercise.TrainingSessionId);
            return View(performedExercise);
        }

        // POST: PerformedExercises/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ExerciseTypeId,TrainingSessionId,Load,SeriesCount,RepsPerSeries")] PerformedExercise performedExercise)
        {
            if (id != performedExercise.Id) return NotFound();

            var session = await _context.TrainingSessions.FindAsync(performedExercise.TrainingSessionId);
            var userId = _userManager.GetUserId(User);

            if (session == null || session.UserId != userId) return Forbid();

            ModelState.Remove("ExerciseType");
            ModelState.Remove("TrainingSession");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(performedExercise);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PerformedExerciseExists(performedExercise.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", performedExercise.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions.Where(t => t.UserId == userId), "Id", "StartTime", performedExercise.TrainingSessionId);
            return View(performedExercise);
        }

        // GET: PerformedExercises/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var performedExercise = await _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (performedExercise == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (performedExercise.TrainingSession.UserId != userId) return Forbid();

            return View(performedExercise);
        }

        // POST: PerformedExercises/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var performedExercise = await _context.PerformedExercises
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (performedExercise != null)
            {
                var userId = _userManager.GetUserId(User);
                if (performedExercise.TrainingSession.UserId == userId)
                {
                    _context.PerformedExercises.Remove(performedExercise);
                    await _context.SaveChangesAsync();
                }
            }
            return RedirectToAction(nameof(Index));
        }

        private bool PerformedExerciseExists(int id)
        {
            return _context.PerformedExercises.Any(e => e.Id == id);
        }
    }
}