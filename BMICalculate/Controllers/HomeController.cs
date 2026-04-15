using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BMICalculate.Models;

namespace BMICalculate.Controllers;

public class HomeController : Controller
{
    private readonly IWebHostEnvironment _env;

    public HomeController(IWebHostEnvironment env)
    {
        _env = env;
    }

    public IActionResult Index()
    {
        return PhysicalFile(Path.Combine(_env.ContentRootPath, "wwwroot", "index.html"), "text/html");
    }

    [HttpPost]
    public IActionResult Calculate(double weight, double height)
    {
        if (weight <= 0 || height <= 0)
        {
            return BadRequest("Invalid weight or height");
        }

        double heightInMeters = height / 100;
        double bmi = weight / (heightInMeters * heightInMeters);

        string category;
        string advice;

        if (bmi < 18.5)
        {
            category = "Underweight";
            advice = "Consider gaining weight through a balanced diet.";
        }
        else if (bmi < 25)
        {
            category = "Normal";
    
            advice = "Great job! Maintain your healthy lifestyle.";
        }
        else if (bmi < 30)
        {
            category = "Overweight";
            advice = "Try incorporating regular exercise.";
        }
        else
        {
            category = "Obese";
            advice = "Please consult a healthcare provider.";
        }

        ViewData["BMI"] = Math.Round(bmi, 1);
        ViewData["Category"] = category;
        ViewData["Advice"] = advice;

        return View("Index");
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
