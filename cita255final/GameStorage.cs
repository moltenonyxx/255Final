using System.Collections.ObjectModel;
using System.Text.Json;

namespace cita255final;

public class GameStorage : ContentView
{
    public GameList SelectedGame { get; set; }
    private static readonly string path = Path.Combine(FileSystem.AppDataDirectory, "games.json");

    public static ObservableCollection<GameList> VideoGameCollection { get; } = Load();

    static ObservableCollection<GameList> Load()
    {
        if (!File.Exists(path))
        {
            return new ObservableCollection<GameList>();
        }

        string json = File.ReadAllText(path);

        return JsonSerializer.Deserialize<ObservableCollection<GameList>>(json) ?? new ObservableCollection<GameList>();


    }

    public static void Save()
    {
        string json = JsonSerializer.Serialize(VideoGameCollection);
        File.WriteAllText(path, json);
    }
}