using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    public class EmployeesController : Controller

    {

        private readonly EmployeeRepository _repository;
        public EmployeesController(EmployeeRepository repository)
        {
            _repository = repository;
        }
        // List all employees
        public async Task<IActionResult> Index(string searchDepartment)
        {
            var employees = await _repository.GetAllAsync();

            if (!string.IsNullOrEmpty(searchDepartment))
            {
                employees = System.Linq.Enumerable.Where(employees, e => e.Department.ToLower().Contains(searchDepartment.ToLower()));
            }

            return View(employees);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                await _repository.AddAsync(employee);
                return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _repository.GetByIdAsync(id);
            if (employee == null)
                return NotFound();

            return View(employee);
        }
        // Handle edit post
        [HttpPost]
        public async Task<IActionResult> Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                await _repository.UpdateAsync(employee);
                return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }

        // Delete confirmation
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _repository.GetByIdAsync(id);
            if (employee == null)
                return NotFound();

            return View(employee);
        }

        // Handle delete
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        
    }
}
