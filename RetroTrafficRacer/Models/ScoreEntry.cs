using System;
using System.ComponentModel.DataAnnotations;

namespace RetroTrafficRacer.Models
{
    public class ScoreEntry
    {
        [Key]
        public int Id { get; set; }  // Унікальний ідентифікатор запису
        public int Rank { get; set; } // ← Це буде порядковий номер

        public int PlayerProfileId { get; set; }

        [Required]
        public virtual PlayerProfile PlayerProfile { get; set; }

        [Required]
        public double Score { get; set; }  // Результат / Бал

        [Required]
        public Difficulty Difficulty { get; set; }  // Складність, на якій грав гравець

        public DateTime DateAchieved { get; set; } = DateTime.Now;  // Дата досягнення результату
    }
}
