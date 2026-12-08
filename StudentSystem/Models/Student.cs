using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace StudentSystem.Models
{
    internal class Student
    {
        [Key]
       public int studentid { get; set; }
       [ MaxLength(100)]
        [Unicode(true)]
        public string name { get; set; }
        [MaxLength(10)]
        public string phonenumber { get; set; }
        public DateTime regesteron { get; set; }
        public DateTime? birthday { get; set; }
    } 
    
    
}        
