using System.Collections.ObjectModel;
using System.Text.Json;

namespace cita255final;

public partial class AddGamePage : ContentPage 
{
    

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
        GameStorage.VideoGameCollection.Add(NewGame);
        GameStorage.Save();
        await DisplayAlertAsync("debug,", $"Games saved:{GameStorage.VideoGameCollection.Count}", "ok");
        gameTitle.Text = "";
        hoursPlayed.Text = "";
        achEarned.Text = "";
        achTotal.Text = "";
        await Shell.Current.GoToAsync("mainpage");
    }

}