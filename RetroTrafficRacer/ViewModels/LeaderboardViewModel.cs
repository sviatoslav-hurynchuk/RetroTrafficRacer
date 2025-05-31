using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using RetroTrafficRacer.Data;
using RetroTrafficRacer.Models;
using static System.Formats.Asn1.AsnWriter;

namespace RetroTrafficRacer.ViewModels
{
    public class LeaderboardViewModel : BaseViewModel
    {
        private readonly GameDbContext _context;

        public ObservableCollection<ScoreEntry> TopScores { get; set; }

        // Подія для навігації назад
        public event Action RequestNavigateToMenu;

        // Команда для кнопки
        public ICommand NavigateToMenuCommand { get; }

        public LeaderboardViewModel()
        {
            _context = new GameDbContext();
            NavigateToMenuCommand = new RelayCommand(OnNavigateToMenu);
            LoadTopScores();
        }

        private void LoadTopScores()
        {
            var top = _context.ScoreEntries
                .Include(se => se.PlayerProfile)
                .AsEnumerable() // переходимо до LINQ to Objects
                .GroupBy(se => se.PlayerProfileId)
                .Select(g => g.OrderByDescending(se => se.Score).First()) // найкращий запис для кожного гравця
                .OrderByDescending(se => se.Score) // сортуємо по рейтингу
                .Take(20) // беремо топ 10
                .ToList();

            TopScores = new ObservableCollection<ScoreEntry>(
     top.Select((score, index) => new ScoreEntry
     {
         Rank = index + 1,
         PlayerProfile = score.PlayerProfile,
         Score = score.Score,
         Difficulty = score.Difficulty,
         DateAchieved = score.DateAchieved
     })
 );
            OnPropertyChanged(nameof(TopScores));
        }


        private void OnNavigateToMenu() => RequestNavigateToMenu?.Invoke();
        
    }
}
