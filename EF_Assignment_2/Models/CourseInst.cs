using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Assignment_2.Models
{
    public class CourseInst
    {
        [Key]
        public int inst_ID { get; set; }
        public int Course{ get; set; }
        public string Evaluate { get; set; }
       

    }
}
