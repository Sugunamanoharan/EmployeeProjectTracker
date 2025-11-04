using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeProjectManagement.Models;

public class ProjectController : Controller
{
    private readonly AppDbContext _context;

    public ProjectController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var projects = _context.Projects
            .Include(p => p.Assignments)
            .ToList();

        return View(projects);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Project project)
    {
        if (project.EndDate.HasValue && project.EndDate < project.StartDate)
        {
            ModelState.AddModelError("EndDate", "End Date must be on or after Start Date.");
        }

        if (ModelState.IsValid)
        {
            _context.Projects.Add(project);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(project);
    }

    public IActionResult Edit(int id)
    {
        var project = _context.Projects.Find(id);
        return View(project);
    }

    [HttpPost]
    public IActionResult Edit(Project project)
    {
        if (project.EndDate.HasValue && project.EndDate < project.StartDate)
        {
            ModelState.AddModelError("EndDate", "End Date must be on or after Start Date.");
        }

        if (ModelState.IsValid)
        {
            _context.Projects.Update(project);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(project);
    }

    public IActionResult Delete(int id)
    {
        var project = _context.Projects
            .Include(p => p.Assignments)
            .FirstOrDefault(p => p.ProjectId == id);

        _context.Projects.Remove(project);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}
