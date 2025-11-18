using BLL.Models;
using BLL.Exceptions;
using DAL;
using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;


namespace BLL
{
    public class EntityService
    {
        private readonly EntityContext ctx;


        public EntityService(EntityContext context)
        {
            ctx = context ?? throw new ArgumentNullException(nameof(context));
        }


        private StudentModel Map(Student s) => new StudentModel
        {
            Id = s.Id,
            FullName = s.FirstName + " " + s.LastName,
            Age = s.Age,
            Course = s.Course,
            StudentCard = s.StudentCard,
            Hobby = s.Hobby,
            IdentificationCode = s.IdentificationCode,
            Skills = new List<string>(s.Skills)
        }; private CourierModel Map(Courier c) => new CourierModel
        {
            Id = c.Id,
            FullName = c.FirstName + " " + c.LastName,
            Age = c.Age,
            Company = c.Company,
            DeliveryExperienceYears = c.DeliveryExperienceYears
        };


        private FiremanModel Map(Fireman f) => new FiremanModel
        {
            Id = f.Id,
            FullName = f.FirstName + " " + f.LastName,
            Age = f.Age,
            Rank = f.Rank,
            YearsOfService = f.YearsOfService
        };


        public IEnumerable<StudentModel> GetAllStudents() => ctx.Students.Select(Map);
        public StudentModel GetStudent(Guid id)
        {
            var s = ctx.Students.FirstOrDefault(x => x.Id == id);
            if (s == null) throw new EntityNotFoundException($"Student with id {id} not found");
            return Map(s);
        }


        public StudentModel AddStudent(StudentModel model)
        {
            var s = new Student
            {
                FirstName = model.FullName.Split(' ')[0],
                LastName = model.FullName.Contains(' ') ? model.FullName.Substring(model.FullName.IndexOf(' ') + 1) : string.Empty,
                Age = model.Age,
                Course = model.Course,
                StudentCard = model.StudentCard,
                Hobby = model.Hobby,
                IdentificationCode = model.IdentificationCode,
                Skills = new List<string>(model.Skills)
            };
            ctx.Students.Add(s);
            return Map(s);
        }
        public void RemoveStudent(Guid id)
        {
            var s = ctx.Students.FirstOrDefault(x => x.Id == id);
            if (s == null) throw new EntityNotFoundException($"Student with id {id} not found");
            ctx.Students.Remove(s);
        }


        public IEnumerable<CourierModel> GetAllCouriers() => ctx.Couriers.Select(Map);
        public CourierModel AddCourier(CourierModel model)
        {
            var c = new Courier
            {
                FirstName = model.FullName.Split(' ')[0],
                LastName = model.FullName.Contains(' ') ? model.FullName.Substring(model.FullName.IndexOf(' ') + 1) : string.Empty,
                Age = model.Age,
                Company = model.Company,
                DeliveryExperienceYears = model.DeliveryExperienceYears
            };
            ctx.Couriers.Add(c);
            return Map(c);
        }


        public IEnumerable<FiremanModel> GetAllFiremen() => ctx.Firemen.Select(Map);
        public FiremanModel AddFireman(FiremanModel model)
        {
            var f = new Fireman
            {
                FirstName = model.FullName.Split(' ')[0],
                LastName = model.FullName.Contains(' ') ? model.FullName.Substring(model.FullName.IndexOf(' ') + 1) : string.Empty,
                Age = model.Age,
                Rank = model.Rank,
                YearsOfService = model.YearsOfService
            };
            ctx.Firemen.Add(f);
            return Map(f);
        }


        public void SaveAll(string providerKey, string studentFile, string courierFile, string firemanFile)
        {
            ctx.SaveStudents(providerKey, studentFile);
            ctx.SaveCouriers(providerKey, courierFile);
            ctx.SaveFiremen(providerKey, firemanFile);
        }


        public void LoadAll(string providerKey, string studentFile, string courierFile, string firemanFile)
        {
            ctx.LoadStudents(providerKey, studentFile);
            ctx.LoadCouriers(providerKey, courierFile);
            ctx.LoadFiremen(providerKey, firemanFile);
        }
    }
}