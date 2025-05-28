using System;
using System.ComponentModel.DataAnnotations;

namespace RetroTrafficRacer.Models
{
    public class ScoreEntry
    {
        [Key]
        public int Id { get; set; }  // Унікальний ідентифікатор запису
        public int PlayerProfileId { get; set; }

        [Required]
        public virtual PlayerProfile PlayerProfile { get; set; }

        [Required]
        public int Score { get; set; }  // Результат / Бал

        [Required]
        public Difficulty Difficulty { get; set; }  // Складність, на якій грав гравець

        public DateTime DateAchieved { get; set; } = DateTime.Now;  // Дата досягнення результату
    }
}
