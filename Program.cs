using StudentSystem.DataAccess;
using StudentSystem.Models;

namespace StudentSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new ApplicationDbContext();

            // Student
            Console.Write("Enter student name: ");
            string name = Console.ReadLine();

            Console.Write("Enter phone number: ");
            string phone = Console.ReadLine();

            var student = new Student
            {
                Name = name,
                PhoneNumber = phone,
                RegisteredOn = DateTime.Now
            };

            context.Students.Add(student);

            // Course
            Console.Write("Enter course name: ");
            string courseName = Console.ReadLine();

            Console.Write("Enter course price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            var course = new Course
            {
                Name = courseName,
                Price = price,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(1)
            };

            context.Courses.Add(course);

            context.SaveChanges();

            Console.WriteLine("Student and Course saved successfully!");
        }
    }
}