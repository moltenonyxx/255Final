namespace cita255final;

public partial class GameListView : ContentView
{
	public GameListView()
	{
		InitializeComponent();
        BindingContext = this;
    }

    private void OnGameSelected(object sender, SelectionChangedEventArgs e)
    {

    }
}