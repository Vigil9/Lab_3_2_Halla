using System;


namespace DAL.Entities
{
    [Serializable]
    public class Student : Person
    {
        public string Course { get; set; }
        public string StudentCard { get; set; }
        public string Hobby { get; set; }
        public string IdentificationCode { get; set; }
    }
}