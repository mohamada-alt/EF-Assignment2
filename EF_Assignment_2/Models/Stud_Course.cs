using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Assignment_2.Models
{
    public class Stud_Course
    {


        [Key]   
        public int Stud_ID { get; set; }
        public int CourseID { get; set; }
        public int Grade { get; set; }
        public object Student { get; internal set; }
    }
}
