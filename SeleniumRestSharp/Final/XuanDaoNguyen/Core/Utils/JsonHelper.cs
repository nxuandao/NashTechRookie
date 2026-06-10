using System.Text.Json;
namespace XuanDaoNguyen.Core.Utils;

public class JsonHelper
{
    public static string FormatJson(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);

            return JsonSerializer.Serialize(
                doc,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });
        }
        catch
        {
            return json;
        }
    }
}
