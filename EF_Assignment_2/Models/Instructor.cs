using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Assignment_2.Models
{
    public class Instructor
    {
        [Key]   
        public int Id { get; set; }
        public string ?Name { get; set; }
        public int Bouns { get; set; }
        public decimal Salary { get; set; }
        public string ?Adress { get; set; }
        public decimal HourRate { get; set; }
        public int Dept_ID { get; set; }

    }
}
