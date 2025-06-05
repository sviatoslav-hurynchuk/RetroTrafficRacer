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
             CarInfo = "Top speed: 120 km/h, Turn speed: 1.0, one life",
             CarType = "Sportscar",
             MaxSpeed = 8.0,
             TurnSpeed = 1.0,
             HasSecondLife = false
         },
         new Car
         {
             Id = 2,
             Name = "Porsche 911",
             Price = 10000,
             ImageSource = "pack://application:,,,/Assets/Porsche.png",
             CarInfo = "Top speed: 150 km/h, Turn speed: 1.1, one life",
             CarType = "Sportscar",
             MaxSpeed = 10.0,
             TurnSpeed = 1.1,
             HasSecondLife = false
         },
         new Car
         {
             Id = 3,
             Name = "Ford GT",
             Price = 25000,
             ImageSource = "pack://application:,,,/Assets/Ford.png",
             CarInfo = "Top speed: 180 km/h, Turn speed: 0.9, two lives",
             CarType = "Supercar",
             MaxSpeed = 12.0,
             TurnSpeed = 0.9,
             HasSecondLife = true
         },
            new Car
            {
                Id = 4,
                Name = "Porsche 987 Boxster",
                Price = 50000,
                ImageSource = "pack://application:,,,/Assets/Boxster.png",
                CarInfo = "Top speed: 165 km/h, Turn speed: 1.2, one life",
                CarType = "Supercar",
                MaxSpeed = 11.0,
                TurnSpeed = 1.2,
                HasSecondLife = false
            },
            new Car
            {
                Id = 5,
                Name = "McLaren P1",
                Price = 125000,
                ImageSource = "pack://application:,,,/Assets/McLaren.png",
                CarInfo = "Top speed: 195 km/h, Turn speed: 1.4, one life",
                CarType = "Hypercar",
                MaxSpeed = 13.0,
                TurnSpeed = 1.4,
                HasSecondLife = false
            },
          new Car
          {
              Id = 6,
              Name = "Bugatti Chiron",
              Price = 250000,
              ImageSource = "pack://application:,,,/Assets/Bugatti.png",
              CarInfo = "Top speed: 225 km/h, Turn speed: 1.3, two lives",
              CarType = "Hypercar",
              MaxSpeed = 15.0,
              TurnSpeed = 1.3,
              HasSecondLife = true
          }
);

    } } }
 
