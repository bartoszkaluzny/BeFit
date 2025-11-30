using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }

        [Display(Name = "Początek treningu")]
        public DateTime StartTime { get; set; }

        [Display(Name = "Koniec treningu")]
        public DateTime EndTime { get; set; }

        // Powiązanie z użytkownikiem
        public string UserId { get; set; }
        public virtual ApplicationUser User { get; set; }

        public virtual ICollection<PerformedExercise> PerformedExercises { get; set; }
    }
}