using System.Collections.ObjectModel;
using System.Text.Json;
using static cita255final.GameList;

namespace cita255final
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<GameList> VideoGameCollection { get; } = new ObservableCollection<GameList>();

        GameList selectedGame;

        public MainPage()
        {
            InitializeComponent();
            Load();
        }

        private void OnQuestSelected(object sender, SelectionChangedEventArgs e)
        {
            selectedGame = e.CurrentSelection.FirstOrDefault() as GameList;
        }

        private async void AddGame(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("addgame");
        }

        string path = Path.Combine(FileSystem.AppDataDirectory, "games.json");

        void Save()
        {
            string json = JsonSerializer.Serialize(VideoGameCollection);
            File.WriteAllText(path, json);
        }

        void Load()
        {
            if (!File.Exists(path)) return;
            string json = File.ReadAllText(path);
            List<GameList> saved =
            JsonSerializer.Deserialize<List<GameList>>(json);
            foreach (GameList q in saved)
                VideoGameCollection.Add(q);
        }
    }
}
