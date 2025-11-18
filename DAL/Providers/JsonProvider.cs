using System.Collections.Generic;
using System.IO;
using System.Text.Json;


namespace DAL.Providers
{
    public class JsonProvider : IDataProvider
    {
        private readonly JsonSerializerOptions opts = new JsonSerializerOptions { WriteIndented = true };
        public void Save<T>(string fileName, IEnumerable<T> items)
        {
            var json = JsonSerializer.Serialize(items, opts);
            File.WriteAllText(fileName, json);
        }


        public List<T> Load<T>(string fileName)
        {
            if (!File.Exists(fileName)) return new List<T>();
            var json = File.ReadAllText(fileName);
            return JsonSerializer.Deserialize<List<T>>(json, opts) ?? new List<T>();
        }
    }
}