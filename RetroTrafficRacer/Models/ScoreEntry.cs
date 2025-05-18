using System;
using System.ComponentModel.DataAnnotations;

namespace RetroTrafficRacer.Models
{
    public class ScoreEntry
    {
        [Key]
        public int Id { get; set; }  // Унікальний ідентифікатор запису

        [Required]
        public string PlayerName { get; set; }  // Ім'я гравця

        [Required]
        public int Score { get; set; }  // Результат / Бал

        [Required]
        public Difficulty Difficulty { get; set; }  // Складність, на якій грав гравець

        public DateTime DateAchieved { get; set; } = DateTime.Now;  // Дата досягнення результату
    }
}
