using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;

namespace XuanDaoNguyen.Utils;
public static class SchemaValidator
{
    public static bool Validate(string json, string schemaPath)
    {
        var schema = JSchema.Parse(File.ReadAllText(schemaPath));
        var jsonObject = JObject.Parse(json);

        return jsonObject.IsValid(schema);
    }
}