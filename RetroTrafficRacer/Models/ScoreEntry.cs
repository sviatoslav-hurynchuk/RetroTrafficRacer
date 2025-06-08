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

        public int CarId { get; set; } 

        public DateTime DateAchieved { get; set; } = DateTime.Now;
    }
}
