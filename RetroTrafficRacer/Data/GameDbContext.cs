using Microsoft.EntityFrameworkCore;
using RetroTrafficRacer.Models;

namespace RetroTrafficRacer.Data
{
    public class GameDbContext : DbContext
    {
        public DbSet<PlayerProfile> PlayerProfiles { get; set; }
        public DbSet<ScoreEntry> ScoreEntries { get; set; }
        public DbSet<Car> Cars { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=RetroTrafficRacerDB;Trusted_Connection=True;");
            }
        }
        public void Seed()
        {
            if (!Cars.Any())
            {
                Cars.AddRange(new[]
                {
            new Car { Name = "Speedster", Price = 0,ImageSource = "pack://application:,,,/Assets/Countach.png", CarInfo = "Balanced starter car", CarType = "Sport"},
            new Car { Name = "Road King", Price = 1000, ImageSource = "pack://application:,,,/Assets/Countach.png", CarInfo = "Fast and sturdy" , CarType = "Sport"},
            new Car { Name = "Flash X", Price = 2500, ImageSource = "pack://application:,,,/Assets/Countach.png", CarInfo = "Very fast but fragile" , CarType = "Sport"}
        });

                SaveChanges();
            }
        }

    }
}
