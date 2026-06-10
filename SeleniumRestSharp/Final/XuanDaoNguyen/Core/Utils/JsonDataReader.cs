using System;
using System.IO;
using Newtonsoft.Json;

namespace XuanDaoNguyen.Core
{
    public static class JsonDataReader
    {
        public static T Read<T>(string relativeFilePath)
        {
            string baseDirectory = AppContext.BaseDirectory;
            string filePath = Path.Combine(baseDirectory, relativeFilePath);

            if (!File.Exists(filePath))
            {
                filePath = Path.GetFullPath(Path.Combine(baseDirectory, "..", "..", "..", relativeFilePath));
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"JSON data file not found: {relativeFilePath}", filePath);
            }

            string json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<T>(json) ?? throw new InvalidOperationException($"Unable to deserialize JSON file: {filePath}");
        }
    }
}
