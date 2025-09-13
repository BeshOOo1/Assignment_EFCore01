using Assignment_EFCore01.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_EFCore01.Context
{
    internal class ItiDbContext : DbContext
    {
        public ItiDbContext() : base()
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = DESKTOP-5K15M44; Database = ItiDb; Trusted_Connection = True; TrustServerCertificate = True");
        }
       
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Department> departments { get; set; }
        public DbSet<Course> courses { get; set; }
        public DbSet<Student> students { get; set; }
        public DbSet<Topic> topics { get; set; }
        public DbSet<StudentCourse> studCourses { get; set; }
        public DbSet<CourseIns> courseIns { get; set; }
        


    }
}
