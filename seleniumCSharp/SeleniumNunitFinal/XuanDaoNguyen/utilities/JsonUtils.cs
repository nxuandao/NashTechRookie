using System.Text.Json;

public class JsonUtils
{
    public static List<T> ReadJsonData<T>(string path)
    {
        string json = File.ReadAllText(path);

        return JsonSerializer.Deserialize<List<T>>(json)!;
    }
}