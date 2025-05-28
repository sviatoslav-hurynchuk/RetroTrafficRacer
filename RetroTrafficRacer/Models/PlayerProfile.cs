using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RetroTrafficRacer.Models
{
    public class PlayerProfile
    {
        [Key]
        public int PlayerProfileId { get; set; }

        public string PlayerName { get; set; } = string.Empty;

        public int Money { get; set; }

        public int? SelectedCarId { get; set; }

        [ForeignKey(nameof(SelectedCarId))]
        public virtual Car SelectedCar { get; set; }

        public virtual ICollection<OwnedCar> OwnedCars { get; set; } = new List<OwnedCar>();

        public virtual ICollection<ScoreEntry> ScoreEntries { get; set; } = new List<ScoreEntry>();
    }


}
