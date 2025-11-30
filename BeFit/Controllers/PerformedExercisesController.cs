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
    [Authorize]
    public class PerformedExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PerformedExercisesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var applicationDbContext = _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .Where(p => p.TrainingSession.UserId == user.Id);

            return View(await applicationDbContext.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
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

        public IActionResult Create()
        {
            var userId = _userManager.GetUserId(User);

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name");

            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions.Where(t => t.UserId == userId), "Id", "StartTime");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ExerciseTypeId,TrainingSessionId,Load,SeriesCount,RepsPerSeries")] PerformedExercise performedExercise)
        {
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

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", performedExercise.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions.Where(t => t.UserId == userId), "Id", "StartTime", performedExercise.TrainingSessionId);
            return View(performedExercise);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var performedExercise = await _context.PerformedExercises
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (performedExercise == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (performedExercise.TrainingSession.UserId != userId) return Forbid();

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", performedExercise.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions.Where(t => t.UserId == userId), "Id", "StartTime", performedExercise.TrainingSessionId);
            return View(performedExercise);
        }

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