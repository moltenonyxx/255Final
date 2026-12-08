using System.Collections.ObjectModel;

namespace cita255final;

public partial class GameListView : ContentView
{
    public ObservableCollection<GameList> VideoGameCollecion => GameStorage.VideoGameCollection;

    public GameList SelectedGame {  get; set; }
	public GameListView()
	{
		InitializeComponent();
        BindingContext = this;
        GameCollection.ItemsSource = GameStorage.VideoGameCollection;

    }
    
    private void OnGameSelected(object sender, SelectionChangedEventArgs e)
    {
        SelectedGame = e.CurrentSelection.FirstOrDefault() as GameList;
    }
}