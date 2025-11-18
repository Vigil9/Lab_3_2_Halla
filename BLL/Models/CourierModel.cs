using System;
using System.Collections.Generic;


namespace BLL.Models
{
    public class CourierModel
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Company { get; set; }
        public int DeliveryExperienceYears { get; set; }
    }
}