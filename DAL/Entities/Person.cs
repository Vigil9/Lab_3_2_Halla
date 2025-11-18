using System;
using System.Collections.Generic;


namespace DAL.Entities
{
    [Serializable]
    public class Person
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public List<string> Skills { get; set; } = new List<string>();
    }
}