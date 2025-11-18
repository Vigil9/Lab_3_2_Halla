using System.Collections.Generic;
using System.Reflection;


namespace DAL.Providers
{
    public class CsvProvider : IDataProvider
    {
        public void Save<T>(string fileName, IEnumerable<T> items)
        {
            var list = items.ToList();
            if (!list.Any()) { File.WriteAllText(fileName, string.Empty); return; }
            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            using var sw = new StreamWriter(fileName);
            sw.WriteLine(string.Join(',', props.Select(p => p.Name)));
            foreach (var it in list)
            {
                var vals = props.Select(p => (p.GetValue(it) ?? string.Empty).ToString().Replace(',', ';'));
                sw.WriteLine(string.Join(',', vals));
            }
        }


        public List<T> Load<T>(string fileName)
        {
            var result = new List<T>();
            if (!File.Exists(fileName)) return result;
            var lines = File.ReadAllLines(fileName);
            if (lines.Length < 2) return result;
            var headers = lines[0].Split(',');
            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            for (int i = 1; i < lines.Length; i++)
            {
                var vals = lines[i].Split(',');
                var instance = System.Activator.CreateInstance<T>();
                for (int j = 0; j < headers.Length && j < vals.Length; j++)
                {
                    var prop = props.FirstOrDefault(p => p.Name == headers[j]);
                    if (prop == null) continue;
                    try
                    {
                        var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                        var safeVal = string.IsNullOrWhiteSpace(vals[j]) ? null : vals[j].Replace(';', ',');
                        if (safeVal == null) continue;
                        var converted = System.Convert.ChangeType(safeVal, targetType);
                        prop.SetValue(instance, converted);
                    }
                    catch { /* ignore conversion errors */ }
                }
                result.Add(instance);
            }
            return result;
        }
    }
}