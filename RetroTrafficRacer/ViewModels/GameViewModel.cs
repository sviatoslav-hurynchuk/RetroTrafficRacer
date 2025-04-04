using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using RetroTrafficRacer.Models;


namespace RetroTrafficRacer.ViewModels
{
   

    public class GameViewModel : INotifyPropertyChanged
    {
        public PlayerCar Player { get; set; } = new PlayerCar { PositionX = 200, PositionY = 400 };
        public ObservableCollection<TrafficCar> Traffic { get; set; } = new ObservableCollection<TrafficCar>();

        public ICommand MoveLeftCommand { get; }
        public ICommand MoveRightCommand { get; }

        public GameViewModel()
        {
            MoveLeftCommand = new RelayCommand(Player.MoveLeft);
            MoveRightCommand = new RelayCommand(Player.MoveRight);


            // Додаємо кілька машин у трафік
            Traffic.Add(new TrafficCar { PositionX = 300, PositionY = 0, Speed = 5 });
            Traffic.Add(new TrafficCar { PositionX = 250, PositionY = -150, Speed = 6 });
        }


        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

}
