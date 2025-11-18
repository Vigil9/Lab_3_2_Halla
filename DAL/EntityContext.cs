using DAL.Entities;
using DAL.Providers;
using System.IO;
using System.Linq;


namespace DAL
{
    public class EntityContext
    {
        public List<Student> Students { get; private set; } = new List<Student>();
        public List<Courier> Couriers { get; private set; } = new List<Courier>();
        public List<Fireman> Firemen { get; private set; } = new List<Fireman>();


        private readonly Dictionary<string, IDataProvider> providers = new Dictionary<string, IDataProvider>(StringComparer.OrdinalIgnoreCase);


        public EntityContext()
        {
            providers["json"] = new JsonProvider();
            providers["xml"] = new XmlProvider();
            providers["bin"] = new BinaryProvider();
            providers["csv"] = new CsvProvider();
        }


        public void RegisterProvider(string key, IDataProvider provider)
        {
            providers[key] = provider;
        }


        public IEnumerable<string> GetProviderKeys() => providers.Keys;


        private IDataProvider GetProvider(string key)
        {
            if (!providers.ContainsKey(key)) throw new InvalidOperationException("Unknown provider: " + key);
            return providers[key];
        }


        public void SaveStudents(string providerKey, string fileName) => GetProvider(providerKey).Save(fileName, Students);
        public void SaveCouriers(string providerKey, string fileName) => GetProvider(providerKey).Save(fileName, Couriers);
        public void SaveFiremen(string providerKey, string fileName) => GetProvider(providerKey).Save(fileName, Firemen);


        public void LoadStudents(string providerKey, string fileName) => Students = GetProvider(providerKey).Load<Student>(fileName);
        public void LoadCouriers(string providerKey, string fileName) => Couriers = GetProvider(providerKey).Load<Courier>(fileName);
        public void LoadFiremen(string providerKey, string fileName) => Firemen = GetProvider(providerKey).Load<Fireman>(fileName);


        public void SeedDemoData()
        {
            Students = new List<Student>
{
new Student { FirstName = "Галла", LastName = "Дамир", Age = 19, Course = "2", StudentCard = "SC001", Hobby = "спорт", IdentificationCode = "1234567890", Skills = new System.Collections.Generic.List<string>{"Грати на гітарі"} },
new Student { FirstName = "Іван", LastName = "Петров", Age = 20, Course = "3", StudentCard = "SC002", Hobby = "читання", IdentificationCode = "0987654321" }
};


            Couriers = new List<Courier>
{
new Courier { FirstName = "Олег", LastName = "Кур'єр", Age = 28, Company = "FastDelivery", DeliveryExperienceYears = 3 }
};


            Firemen = new List<Fireman>
{
new Fireman { FirstName = "Петро", LastName = "Пожежний", Age = 35, Rank = "Senior", YearsOfService = 10 }
};
        }
    }
}