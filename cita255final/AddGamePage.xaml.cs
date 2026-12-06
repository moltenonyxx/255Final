using System.Collections.ObjectModel;
using System.Text.Json;

namespace cita255final;

public partial class AddGamePage : ContentPage 
{
    public ObservableCollection<GameList> VideoGameCollection { get; } = new ObservableCollection<GameList>();

	public AddGamePage()
	{
		InitializeComponent();
        BindingContext = this;
	}

    private async void AddNewGame(object sender, EventArgs e)
    {
        string Title = gameTitle.Text;
        string Hours = hoursPlayed.Text;
        string AchievementsEarned = achEarned.Text;
        string AchievementsTotal = achTotal.Text;
        if (!int.TryParse(achTotal.Text, out int Total) || Total < 0)
        {
            await DisplayAlertAsync("Invalid Input", "Please enter a valid total", "OK");
            return;
        }
        if (!int.TryParse(achEarned.Text, out int Earned) || Earned > Total)
        {
            await DisplayAlertAsync("Invalid Input", "Please enter a valid number of Achievements", "OK");
            return;
        }
        if (string.IsNullOrWhiteSpace(Title) || string.IsNullOrWhiteSpace(Hours) || string.IsNullOrWhiteSpace(AchievementsEarned) || string.IsNullOrWhiteSpace(AchievementsTotal))
        {
            await DisplayAlertAsync("Invalid Input", "Please fill in all the boxes", "OK");
            return;
        }
        GameList NewGame = new GameList { Title = Title, Hours = Hours, AchievementsEarned = Earned, AchievementsTotal = Total};
        VideoGameCollection.Add(NewGame);
        Save();
        gameTitle.Text = null;
        hoursPlayed.Text = null;
        achEarned.Text = null;
        achTotal.Text = null;
        await Shell.Current.GoToAsync("mainpage");
    }

    string path = Path.Combine(FileSystem.AppDataDirectory, "games.json");

    void Save()
    {
        string json = JsonSerializer.Serialize(VideoGameCollection);
        File.WriteAllText(path, json);
    }
}