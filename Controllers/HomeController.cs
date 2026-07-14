using BindMultipModel.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace BindMultipModel.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<Student> students = new List<Student>
            {
                new Student { Id = 1, Name = "Dipak", Gender = "Male", Standard = 10 },
                new Student { Id = 2, Name = "Sakshi", Gender = "Female", Standard = 9 },
                new Student { Id = 3, Name = "Ram", Gender = "Male", Standard = 8 },
                new Student { Id = 4, Name = "Vashali", Gender = "Female", Standard = 5},
            };
            List<Teacher> teachers = new List<Teacher>
            {
                new Teacher { Id = 1, Name = "Dipak", Qulification = "M Tech", Salary = 15000 },
                new Teacher { Id = 2, Name = "Pranav", Qulification = "B Tech", Salary = 15000 },
                new Teacher { Id = 3, Name = "Sharayu", Qulification = "MCA", Salary = 12000 },
                new Teacher { Id = 4, Name = "Mansvi", Qulification = "MBA", Salary = 12000 },
            };

            SchoolViewModel svm = new SchoolViewModel()
            {
                //MyStudent = students,
                MyTeacher = teachers
            };
            return View(svm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
