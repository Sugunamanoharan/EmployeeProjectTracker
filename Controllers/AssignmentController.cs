using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeProjectManagement.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;

namespace EmployeeProjectManagement.Controllers
{

    public class AssignmentController : Controller
    {
        private readonly AppDbContext _context;

        public AssignmentController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var assignments = _context.Assignments
                .Include(a => a.Employee)
                .Include(a => a.Project)
                .ToList();

            return View(assignments);
        }

        public IActionResult Create()
        {
            ViewBag.EmployeeId = new SelectList(_context.Employees, "EmployeeId", "FullName");
            ViewBag.ProjectId = new SelectList(_context.Projects, "ProjectId", "Name");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Assignment assignment)
        {
            bool exists = _context.Assignments.Any(a =>
                a.EmployeeId == assignment.EmployeeId &&
                a.ProjectId == assignment.ProjectId
            );

            if (exists)
            {
                ModelState.AddModelError("", "This employee is already assigned to this project.");
            }

            if (ModelState.IsValid)
            {
                _context.Assignments.Add(assignment);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.EmployeeId = new SelectList(_context.Employees, "EmployeeId", "FullName");
            ViewBag.ProjectId = new SelectList(_context.Projects, "ProjectId", "Name");
            return View(assignment);
        }
      

        public IActionResult Edit(int id)
        {
            var assignment = _context.Assignments
                .Include(a => a.Employee)
                .Include(a => a.Project)
                .FirstOrDefault(a => a.AssignmentId == id);

            if (assignment == null)
            {
                return NotFound();
            }

            ViewBag.EmployeeId = new SelectList(_context.Employees, "EmployeeId", "FullName", assignment.EmployeeId);
            ViewBag.ProjectId = new SelectList(_context.Projects, "ProjectId", "Name", assignment.ProjectId);

            return View(assignment);
        }


        [HttpPost]
        public IActionResult Edit(Assignment assignment)
        {
            if (ModelState.IsValid)
            {
                _context.Assignments.Update(assignment);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.EmployeeId = new SelectList(_context.Employees, "EmployeeId", "FullName", assignment.EmployeeId);
            ViewBag.ProjectId = new SelectList(_context.Projects, "ProjectId", "Name", assignment.ProjectId);

            return View(assignment);
        }
        public IActionResult Details(int id)
        {
            var assignment = _context.Assignments
                .Include(a => a.Employee)
                .Include(a => a.Project)
                .FirstOrDefault(a => a.AssignmentId == id);

            if (assignment == null)
                return NotFound();

            return View(assignment);
        }

        public IActionResult Delete(int id)
        {
            var assignment = _context.Assignments.Find(id);
            _context.Assignments.Remove(assignment);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}