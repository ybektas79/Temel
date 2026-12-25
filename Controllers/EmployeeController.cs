using Microsoft.AspNetCore.Mvc;
using Temel.Models;

namespace Temel.Controllers
{ 
    public class EmployeeController:Controller
    {
        public IActionResult Index1()
        {
            string mesaj = $"Merhaba Dünya. {DateTime.Now.ToString()}";
            return View("Index1", mesaj);
        }

        public IActionResult Index2()
        {
            var names = new String[]
            {
                "Ahmet",
                "Mehmet",
                "Osman"
            };
           return View("Index2",names); 
        }

        public IActionResult Index3()
        {
            var list = new List<Employee>()
            {
                new Employee(){Id=1, FirstName ="Yasin",    LastName="Bektaş",      Age = 27},
                new Employee(){Id=2, FirstName ="Mehmet",   LastName="sdfBektaş",   Age = 29},
                new Employee(){Id=3, FirstName ="Osman",    LastName="Befdgfdktaş", Age = 23}
            };
            return View("Index3", list);
        }

    }
   
}