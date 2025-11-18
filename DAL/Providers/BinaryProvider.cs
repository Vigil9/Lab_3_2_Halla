#pragma warning disable SYSLIB0011

using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace DAL.Providers
{
    public class BinaryProvider : IDataProvider
    {
        public void Save<T>(string fileName, IEnumerable<T> items)
        {
            using var fs = new FileStream(fileName, FileMode.Create);
            var bf = new BinaryFormatter();
            bf.Serialize(fs, new List<T>(items));
        }

        public List<T> Load<T>(string fileName)
        {
            if (!File.Exists(fileName))
                return new List<T>();

            using var fs = new FileStream(fileName, FileMode.Open);
            var bf = new BinaryFormatter();
            return (List<T>)bf.Deserialize(fs);
        }
    }
}

#pragma warning restore SYSLIB0011