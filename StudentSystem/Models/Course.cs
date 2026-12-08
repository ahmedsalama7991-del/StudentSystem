using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace StudentSystem.Models
{
    internal class Course
    {
        [Key]
       public int course_id { get; set; }
        [MaxLength(80)]
        [Unicode(false)]
        public string name { get; set; }
        [Unicode(false)]
        public string? describtion { get; set;}
        public DateTime start_date { get; set;}
        public DateTime end_date { get; set; }
        public decimal price { get; set; }
    }
}
