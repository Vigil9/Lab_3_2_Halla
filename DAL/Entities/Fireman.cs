using System;


namespace DAL.Entities
{
    [Serializable]
    public class Fireman : Person
    {
        public string Rank { get; set; }
        public int YearsOfService { get; set; }
    }
}