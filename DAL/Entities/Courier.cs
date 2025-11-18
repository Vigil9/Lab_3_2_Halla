using System;


namespace DAL.Entities
{
    [Serializable]
    public class Courier : Person
    {
        public string Company { get; set; }
        public int DeliveryExperienceYears { get; set; }
    }
}