using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class EmployeesController : Controller
    {
        private EmployeeContext _db;
        public EmployeesController(EmployeeContext employee)
        {
            _db = employee;
        }
        public IActionResult Index()
        {
           var mdel= _db.Employees.ToList();
            return View(mdel);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            _db.Employees.Add(employee);
            if (_db.SaveChanges() > 0) {
                return RedirectToAction("Index");
            }
            ModelState.AddModelError("", "Failed to create employee.");
            return View(employee);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var model = _db.Employees.Find(id);
            return View(model);
        }
        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            _db.Employees.Entry(employee).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            if (_db.SaveChanges() > 0)
            {
                return RedirectToAction("Index");
            }
            ModelState.AddModelError("", "Failed to create employee.");
            return View(employee);
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var model = _db.Employees.Find(id);
            _db.Employees.Remove(model);

            _db.SaveChanges();
          
                return RedirectToAction("Index");
           
             
        }
    }
}
