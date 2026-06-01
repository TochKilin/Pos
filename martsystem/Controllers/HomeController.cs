using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using martsystem.Models;
using martsystem.Data;

namespace martsystem.Controllers;

public class HomeController : BaseController
{
    public HomeController(Connection db) : base(db) {}
        public IActionResult Index()
    {
        return View();
    }

}
