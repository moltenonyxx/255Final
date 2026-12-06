namespace cita255final;

public class GameList : ContentPage
{
    public class Quest
    {
        public required string Title { get; set; }
        public required string Hours { get; set; }
        public int Achievements { get; set; }
    }
}