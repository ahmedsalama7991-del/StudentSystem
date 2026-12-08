using Microsoft.EntityFrameworkCore;
using StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static System.Net.Mime.MediaTypeNames;

namespace StudentSystem.Data
{
    internal class ApplicationDbcontext:DbContext
    {
        public DbSet<Student> students { get; set; }
        public DbSet<Course> courses { get; set; }
        public DbSet<Resource> Resources {  get; set;}
        public DbSet<Homework> Homeworks { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source =.;initial catalog = StudentSystem ; Integrated Security = True; Connect Timeout = 30; Encrypt = True; Trust Server Certificate = True;");
        }
        
    }
}
