using System.Collections.ObjectModel;
using System.Text.Json;

namespace cita255final
{
    public partial class MainPage : ContentPage
    {

        
        public ObservableCollection<GameList> VideoGameCollection => GameStorage.VideoGameCollection;

        GameList selectedGame;

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;

            System.Diagnostics.Debug.WriteLine($"Games in storage: {GameStorage.VideoGameCollection.Count}");

            
        }

        private void OnGameSelected(object sender, SelectionChangedEventArgs e)
        {
            selectedGame = e.CurrentSelection.FirstOrDefault() as GameList;
        }

        private async void AddGame(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("addgame");
        }

        private async void DeleteGame(object sender, EventArgs e)
        {
            GameList selectedGame = GameListView.SelectedGame;
            if (selectedGame == null)
            {
                DisplayAlertAsync("Nothing Selected", "Please select a Game", "OK");
                return;
            }

            bool answer = await DisplayAlertAsync("Delete Game", $"Are you sure you want to delete {selectedGame.Title}?", "Yes", "No");
            if (answer)
            {
                GameStorage.VideoGameCollection.Remove(selectedGame);
                GameStorage.Save();
                GameListView.SelectedGame = null;
                GameListView.GameCollection.SelectedItem = null;
            }
        }

        private async void GameAch(object sender, EventArgs e)
        {
            GameList picked = GameListView.SelectedGame;

            if (picked == null)
            {
                DisplayAlertAsync("Nothing Selected", "Please select a Game", "OK");
                return;
            }

            int index = GameStorage.VideoGameCollection.IndexOf(picked);

            await Shell.Current.GoToAsync($"detailpage?indexProperty={index}");
        }
    }
}
