using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Nazwa ćwiczenia nie może przekraczać 50 znaków.")]
        [Display(Name = "Nazwa ćwiczenia")]
        public string Name { get; set; }
        public virtual ICollection<PerformedExercise> PerformedExercises { get; set; }
    }
}