using BasicDataManagementApp.Data;
using BasicDataManagementApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace BasicDataManagementApp.Controllers;

public class StudentsController : Controller
{
    private readonly StudentRepository _repository;

    public StudentsController(StudentRepository repository)
    {
        _repository = repository;
    }

    public IActionResult Index()
    {
        var students = _repository.GetAll();
        return View(students);
    }

    public IActionResult Create()
    {
        return View(new Student());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Student student)
    {
        if (student.EnrollmentDate.Date > DateTime.Today)
        {
            ModelState.AddModelError("EnrollmentDate", "Enrollment date cannot be in the future.");
        }

        if (!ModelState.IsValid)
        {
            return View(student);
        }

        _repository.Add(student);
        TempData["SuccessMessage"] = "Student added successfully.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var student = _repository.GetById(id);
        if (student == null)
        {
            return NotFound();
        }

        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Student student)
    {
        if (id != student.Id)
        {
            return BadRequest();
        }

        if (student.EnrollmentDate.Date > DateTime.Today)
        {
            ModelState.AddModelError("EnrollmentDate", "Enrollment date cannot be in the future.");
        }

        if (!ModelState.IsValid)
        {
            return View(student);
        }

        _repository.Update(student);
        TempData["SuccessMessage"] = "Student updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        var student = _repository.GetById(id);
        if (student == null)
        {
            return NotFound();
        }

        return View(student);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        _repository.Delete(id);
        TempData["SuccessMessage"] = "Student deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
