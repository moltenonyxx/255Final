namespace cita255final
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("mainpage", typeof(MainPage));

            Routing.RegisterRoute("addgame", typeof(AddGamePage));
            Routing.RegisterRoute("detailpage", typeof(AchDetailPage));
        }
    }
}
