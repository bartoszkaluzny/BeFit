using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers
{
    [Authorize]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public StatsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var fourWeeksAgo = DateTime.Now.AddDays(-28);

            var statsQuery = _context.PerformedExercises
                .Include(pe => pe.ExerciseType)
                .Include(pe => pe.TrainingSession)
                .Where(pe => pe.TrainingSession.UserId == user.Id)
                .GroupBy(pe => pe.ExerciseType.Name)
                .Select(g => new ExerciseStatsViewModel
                {
                    ExerciseName = g.Key,
                    UsageCountLast4Weeks = g.Count(x => x.TrainingSession.StartTime >= fourWeeksAgo),
                    TotalRepsAllTime = g.Sum(x => x.SeriesCount * x.RepsPerSeries),
                    AverageLoad = g.Average(x => x.Load),
                    MaxLoad = g.Max(x => x.Load)
                });

            return View(await statsQuery.ToListAsync());
        }
    }
}