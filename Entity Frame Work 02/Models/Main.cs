using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.EntityFrameworkCore;

namespace Entity_Frame_Work_02.Models
{
    internal class Main : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Stud_Course>().HasKey(SC => new { SC.CourseID, SC.StudentId });
            modelBuilder.Entity<Course_Inst>().HasKey(CI => new { CI.Course_ID, CI.inst_ID });
            modelBuilder.Entity<Instructor>().HasKey(I => I.DepartmentID);
            modelBuilder.Entity<Department>().HasKey(D => D.InstructorID);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server =.; DataBase = Iti02EntityFrameWork;Trusted_Connection=true; TrustServerCertificate = true");
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Course> Course_ { get; set; }
        public DbSet<Department> Departments { get; set; }

        //public DbSet<Course_Inst> Course_Insts { get; set; }
        //public DbSet<Stud_Course> Stud_Courses { get; set; }
    }
}
