using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using martsystem.Models;

namespace martsystem.Controllers;

public class ImagePageController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
    public IActionResult ImagePage()
    {
        return View();
    }

}
