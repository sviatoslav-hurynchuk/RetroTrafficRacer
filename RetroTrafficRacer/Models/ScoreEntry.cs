using System;
using System.ComponentModel.DataAnnotations;

namespace RetroTrafficRacer.Models
{
    public class ScoreEntry
    {
        [Key]
        public int Id { get; set; }

        public int Rank { get; set; }

        public int PlayerProfileId { get; set; }

        [Required]
        public virtual PlayerProfile PlayerProfile { get; set; }

        [Required]
        public double Score { get; set; }

        [Required]
        public Difficulty Difficulty { get; set; }

        [Required]
        public TimeSpan SurvivalTime { get; set; } // Скільки часу гравець протримався

        public int CarId { get; set; } // ID авто, яким гравець грав

        public DateTime DateAchieved { get; set; } = DateTime.Now;
    }
}
