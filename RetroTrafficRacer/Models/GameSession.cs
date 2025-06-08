using System;

namespace RetroTrafficRacer.Models
{
    public class GameSession
    {
        private static GameSession? _instance;

        public static GameSession Instance => _instance ??= new GameSession();

        private GameSession() { }

        public PlayerProfile? CurrentPlayer { get; set; }
        public PlayerProfile? CurrentPlayer2 { get; set; }


        public Car? CurrentCar { get; set; }
    }
}
