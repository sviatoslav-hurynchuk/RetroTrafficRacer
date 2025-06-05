using System;

namespace RetroTrafficRacer.Models
{
    public class GameSession
    {
        private static GameSession? _instance;

        // Публічний доступ до єдиного екземпляру
        public static GameSession Instance => _instance ??= new GameSession();

        // Приватний конструктор — щоб заборонити створення ззовні
        private GameSession() { }

        public PlayerProfile? CurrentPlayer { get; set; }
        public PlayerProfile? CurrentPlayer2 { get; set; }


        public Car? CurrentCar { get; set; } // Додай, якщо потрібно оновлювати машину глобально
    }
}
