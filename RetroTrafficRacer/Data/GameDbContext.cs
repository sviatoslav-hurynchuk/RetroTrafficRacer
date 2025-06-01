using Microsoft.EntityFrameworkCore;
using RetroTrafficRacer.Models;

namespace RetroTrafficRacer.Data
{ 
public class GameDbContext : DbContext
{
    public DbSet<PlayerProfile> PlayerProfiles { get; set; }
    public DbSet<Car> Cars { get; set; }
    public DbSet<OwnedCar> OwnedCars { get; set; }
    public DbSet<ScoreEntry> ScoreEntries { get; set; }

        public GameDbContext() : base(
         new DbContextOptionsBuilder<GameDbContext>()
         .UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=RetroTrafficRacerDb;Integrated Security=True")
         .Options)
        {
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // додай це на початок або кінець
        // Композитний ключ для таблиці зв’язку
        modelBuilder.Entity<OwnedCar>()
            .HasKey(oc => new { oc.PlayerProfileId, oc.CarId });

        // Зв’язки
        modelBuilder.Entity<OwnedCar>()
            .HasOne(oc => oc.PlayerProfile)
            .WithMany(p => p.OwnedCars)
            .HasForeignKey(oc => oc.PlayerProfileId);

        modelBuilder.Entity<OwnedCar>()
            .HasOne(oc => oc.Car)
            .WithMany()
            .HasForeignKey(oc => oc.CarId);

        // One-to-many для ScoreEntry
        modelBuilder.Entity<ScoreEntry>()
            .HasOne(s => s.PlayerProfile)
            .WithMany(p => p.ScoreEntries)
            .HasForeignKey(s => s.PlayerProfileId);
            modelBuilder.Entity<Car>().HasData(
         new Car
         {
             Id = 1,
             Name = "Lamborghini Countach",
             Price = 0,
             ImageSource = "pack://application:,,,/Assets/Countach.png",
             CarInfo = "Balanced starter car",
             CarType = "Sport",
             MaxSpeed = 8.0,
             TurnSpeed = 1.0,
             HasSecondLife = false
         },
         new Car
         {
             Id = 2,
             Name = "Porsche 911",
             Price = 1000,
             ImageSource = "pack://application:,,,/Assets/Porsche.png",
             CarInfo = "Fast and sturdy",
             CarType = "Sport",
             MaxSpeed = 10.0,
             TurnSpeed = 1.1,
             HasSecondLife = false
         },
         new Car
         {
             Id = 3,
             Name = "Ford GT",
             Price = 2500,
             ImageSource = "pack://application:,,,/Assets/Ford.png",
             CarInfo = "Very fast but fragile",
             CarType = "Sport",
             MaxSpeed = 12.0,
             TurnSpeed = 0.9,
             HasSecondLife = true
         }
);

    } } }
 
