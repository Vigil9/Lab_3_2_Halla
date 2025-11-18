using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;


namespace DAL.Providers
{
    public class XmlProvider : IDataProvider
    {
        public void Save<T>(string fileName, IEnumerable<T> items)
        {
            var ser = new XmlSerializer(typeof(List<T>));
            using var fs = new FileStream(fileName, FileMode.Create);
            ser.Serialize(fs, new List<T>(items));
        }


        public List<T> Load<T>(string fileName)
        {
            if (!File.Exists(fileName)) return new List<T>();
            var ser = new XmlSerializer(typeof(List<T>));
            using var fs = new FileStream(fileName, FileMode.Open);
            return (List<T>)ser.Deserialize(fs);
        }
    }
}