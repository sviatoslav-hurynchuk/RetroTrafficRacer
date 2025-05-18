using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RetroTrafficRacer.Models
{
    public class PlayerProfile
    {
        [Key]
        public int PlayerProfileId { get; set; }  // Унікальний ідентифікатор
        public string PlayerName { get; set; } = string.Empty;

        public int Money { get; set; }

        // Навігаційна властивість - список власних машин
        public virtual List<Car> OwnedCars { get; set; } = new();

        // Вибрана машина - один об'єкт Car
        public int? SelectedCarId { get; set; }  // зовнішній ключ (nullable, якщо може не бути)
        [ForeignKey("SelectedCarId")]
        public virtual Car SelectedCar { get; set; }
    }
}
