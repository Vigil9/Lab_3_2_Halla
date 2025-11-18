using System;
using System.Collections.Generic;


namespace BLL.Models
{
    public class StudentModel
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Course { get; set; }
        public string StudentCard { get; set; }
        public string Hobby { get; set; }
        public string IdentificationCode { get; set; }
        public List<string> Skills { get; set; } = new List<string>();
    }
}