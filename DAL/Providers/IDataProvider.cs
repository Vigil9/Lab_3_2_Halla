using System.Collections.Generic;


namespace DAL.Providers
{
    public interface IDataProvider
    {
        void Save<T>(string fileName, IEnumerable<T> items);
        List<T> Load<T>(string fileName);
    }
}