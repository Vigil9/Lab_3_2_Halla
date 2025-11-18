using System;
using System.Collections.Generic;


namespace BLL.Models
{
    public class FiremanModel
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Rank { get; set; }
        public int YearsOfService { get; set; }
    }
}