
using EF_Assignment_2.Context;
using EF_Assignment_2.Models;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main(string[] args)
    {
        using ITIDbContext context = new ITIDbContext();

        #region add

        Course corse = new Course
        {
            Name = "c#",
            Description = "description",
            Duration = 6,
            Top_id = 1

        };

        CourseInst courseInst = new CourseInst
        {
            Course = 1,
            Evaluate = "very good",
           

        };

        Department dept1 = new Department
        {
            Name = "IT",
            Ins_ID = 1,
            HiringDate = DateTime.Now
        };

        Instructor inst1 = new Instructor
        {
            Name = "mohamed",
            Salary = 20000,
            Adress = "menofia",
            Bouns = 2000,
            Dept_ID = 1,
            HourRate = 1000,
        };

        Stud_Course stud_Course = new Stud_Course
        {
            CourseID = 1,
            Grade = 30,



        };

        Student stud1 = new Student
        {

            Fname = "mohamed",
            Lname = "hamada",
            Age = 24,
            Dep_id = 1,
            Address = "menofia"

        };

        Topic top1 = new Topic
        {
            Name = "c#"
        };

        //context.Courses.Add(corse);
        //context.SaveChanges();
        //context.CourseInst.Add(courseInst);
        //context.SaveChanges();
        //context.Departments.Add(dept1);
        //context.SaveChanges();
        //context.Instructors.Add(inst1);
        //context.SaveChanges();
        //context.Stud_Course.Add(stud_Course);
        //context.SaveChanges();
        //context.Students.Add(stud1);
        //context.SaveChanges();
        //context.Topics.Add(top1);
        //context.SaveChanges();


        #endregion

        #region Read


        //var course = context.Courses.FirstOrDefaultAsync(course => course.Id == 1).Result;
        //Console.WriteLine(course.Name);

        //var CourseInst = context.CourseInst.FirstOrDefaultAsync(CourseInst => CourseInst.Course == 1).Result;
        //Console.WriteLine(CourseInst.Evaluate);

        //var dept = context.Departments.FirstOrDefaultAsync(dept => dept.Id == 1).Result;
        //Console.WriteLine(dept.Name);

        //var inst = context.Instructors.FirstOrDefaultAsync(inst => inst.Id == 1).Result;
        //Console.WriteLine(inst.Name);

        //var stud_course = context.Stud_Course.FirstOrDefaultAsync(stud_course => stud_course.Stud_ID == 1).Result;
        //Console.WriteLine(stud_course.Grade);

        //var student = context.Students.FirstOrDefaultAsync(student => student.Id == 1).Result;
        //Console.WriteLine(student.Fname);

        //var topic = context.Topics.FirstOrDefaultAsync(topic => topic.Id == 1).Result;
        //Console.WriteLine(topic.Name);

        #endregion

        #region Update

        //var CourseInst = context.CourseInst.AsNoTracking().FirstOrDefaultAsync(CourseInst => CourseInst.Course == 1).Result;
        //courseInst.Course = 5;
        //context.SaveChanges();
        //Console.WriteLine(CourseInst.Course);

        //var dept = context.Departments.AsNoTracking().FirstOrDefaultAsync(dept => dept.Id == 1).Result;
        //dept.Name = "CS";
        //context.SaveChanges();
        //Console.WriteLine(dept.Name);

        //var inst = context.Instructors.AsNoTracking().FirstOrDefaultAsync(inst => inst.Id == 1).Result;
        //inst.Name = "ali";
        //context.SaveChanges();
        //Console.WriteLine(inst.Name);

        //var stud_course = context.Stud_Course.AsNoTracking().FirstOrDefaultAsync(stud_course => stud_course.Stud_ID == 1).Result;
        //stud_Course.CourseID = 4;
        //context.SaveChanges();
        //Console.WriteLine(stud_course.CourseID);

        //var student = context.Students.AsNoTracking().FirstOrDefaultAsync(student => student.Id == 1).Result;
        //student.Fname = "ahmed";
        //context.SaveChanges();
        //Console.WriteLine(student.Fname);

        //var topic = context.Topics.AsNoTracking().FirstOrDefaultAsync(topic => topic.Id == 1).Result;
        //topic.Name= "java";
        //context.SaveChanges();
        //Console.WriteLine(topic.Name);




        #endregion

        #region Delete

        //var stud_course = context.Stud_Course.AsNoTracking().FirstOrDefaultAsync(stud_course => stud_course.Stud_ID == 1).Result;

        //if (stud_course != null)
        //{
        //    context.Remove(stud_course);
        //    context.SaveChanges();
        //} 

        //var student = context.Students.AsNoTracking().FirstOrDefaultAsync(student => student.Id == 1).Result;
        //if (stud_course != null)
        //{
        //    context.Remove(student);
        //    context.SaveChanges();
        //}

        //var topic = context.Topics.AsNoTracking().FirstOrDefaultAsync(topic => topic.Id == 1).Result;
        //if (stud_course  != null)
        //{
        //    context.Remove(topic);
        //    context.SaveChanges();
        //}

        #endregion




    }
}