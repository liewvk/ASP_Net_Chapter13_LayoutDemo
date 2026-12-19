using LayoutDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace LayoutDemo.Controllers;

public class CoursesController : Controller
{
    public IActionResult Index()
    {
        var courses = new List<Course>
        {
            new() { Title = "C# Basics",
                Description = "Learn essential C# skills.",
                Fee = 120m },
            new() { Title = "Web Development",
                Description = "Build responsive websites.",
                Fee = 180m },
            new() { Title = "AI Fundamentals",
                Description = "Explore practical AI concepts.",
                Fee = 200m }
        };
        return View(courses);
    }
}

