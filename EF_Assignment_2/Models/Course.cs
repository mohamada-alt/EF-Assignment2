using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Assignment_2.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
        public int Duration { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public int Top_id { get; set; }

        public ICollection<Stud_Course> Stud_Courses { get; set; }


    }
}
