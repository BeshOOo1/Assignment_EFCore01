using Assignment_EFCore01.Context;
using Assignment_EFCore01.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment_EFCore01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ItiDbContext MyItiDb = new ItiDbContext();


            #region CRUD Operations

            #region Instructors
            #region Insert

            //Instructor Inst01 = new Instructor() { Name = "Mohamed", Bouns = 25, Salary = 10000, Address = "Bheira", HourRate = 8 };
            //Instructor Inst02 = new Instructor() { Name = "Salma", Bouns = 25, Salary = 8000, HourRate = 8, Address = "Alex" };

            //Console.WriteLine(MyItiDb.Entry(Inst01).State);

            //MyItiDb.Add(Inst01);
            //MyItiDb.Add(Inst02);

            //Console.WriteLine(MyItiDb.Entry(Inst01).State);

            //MyItiDb.SaveChanges();

            //Console.WriteLine(MyItiDb.Entry(Inst01).State);

            #endregion

            #region Select

            //var instructor = (from Inst in MyItiDb.Instructors
            //                  where Inst.InstructorId == 1
            //                  select Inst).FirstOrDefault();

            //Console.WriteLine(instructor?.Name ?? "NO");
            #endregion

            #region Update
            //Console.WriteLine(MyItiDb.Entry(instructor).State);

            //instructor.Name = "MohamedBeher";

            //Console.WriteLine(MyItiDb.Entry(instructor).State);

            //MyItiDb.SaveChanges();

            //Console.WriteLine(MyItiDb.Entry(instructor).State);
            #endregion

            #region Delete
            //Console.WriteLine(MyItiDb.Entry(instructor).State);

            //MyItiDb.Remove(instructor);

            //Console.WriteLine(MyItiDb.Entry(instructor).State);

            //MyItiDb.SaveChanges();

            //Console.WriteLine(MyItiDb.Entry(instructor).State);

            #endregion
            #endregion

            #region Department

            #region Insert
            //Department Dep01 = new Department() { Name = "D01", HiringDate = DateTime.Now };
            //Department Dep02 = new Department() { Name = "D02", HiringDate = DateTime.Now };

            //Console.WriteLine(MyItiDb.Entry(Dep01).State);

            //MyItiDb.Set<Department>().Add(Dep01);
            //MyItiDb.Set<Department>().Add(Dep02);

            //Console.WriteLine(MyItiDb.Entry(Dep01).State);

            //MyItiDb.SaveChanges();

            //Console.WriteLine(MyItiDb.Entry(Dep01).State);
            #endregion

            #region Select

            //var department = (from D in MyItiDb.Set<Department>()
            //                  where D.Id == 30
            //                  select D).FirstOrDefault();
            //Console.WriteLine(department?.Name ?? "NO");
            #endregion

            #region Update

            //department.Name = "C";
            //MyItiDb.SaveChanges();

            #endregion

            #region Delete

            //MyItiDb.Remove(department);
            //MyItiDb.SaveChanges();
            #endregion

            #endregion

            #endregion

        }
    }
}
