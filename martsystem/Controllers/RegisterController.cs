using Microsoft.AspNetCore.Mvc;
using martsystem.Data;
using martsystem.Models;

namespace martsystem.Controllers;

[Route("[controller]")]
public class RegisterController : Controller
{
    private readonly Connection _db;

    private readonly IWebHostEnvironment _env;

    public RegisterController(Connection db, IWebHostEnvironment env)
    {
        _db  = db;
        _env = env;
    }

    public IActionResult Index() => View();
    [HttpPost("Submit")]
    public IActionResult Submit([FromForm] RegisterRequest req, IFormFile? logo)
    {
    try
    {
    if (string.IsNullOrWhiteSpace(req.NameEn) ||
        string.IsNullOrWhiteSpace(req.FirstName) ||
        string.IsNullOrWhiteSpace(req.Email) ||
        string.IsNullOrWhiteSpace(req.Password))
    {
        return Json(new { success = false, message = "Please complete" });
    }

    if (_db.users.Any(u => u.Email == req.Email))
        return Json(new { success = false, message = "Email already use" });
    string? logoPath = null;
    if (logo != null && logo.Length > 0)
    {
        var dir = Path.Combine(_env.WebRootPath, "uploads", "logos");
        Directory.CreateDirectory(dir);
        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(logo.FileName)}";
        using var stream = new FileStream(Path.Combine(dir, fileName), FileMode.Create);
        logo.CopyTo(stream);
        logoPath = $"/uploads/logos/{fileName}";
    }

    var business = new BusinesModel
    {
        NameKh    = req.NameKh,
        NameEn    = req.NameEn,
        Currency  = req.Currency,
        BizType   = req.BizType,
        Address   = req.Address,
        LogoPath  = logoPath,
        CreatedAt = DateTime.Now
    };
    _db.businesses.Add(business);
    _db.SaveChanges();
    var user = new UserModel
    {
        BusinessId = business.Id,
        FirstName  = req.FirstName,
        LastName   = req.LastName ?? "",
        Email      = req.Email,
        Phone      = req.Phone,
        Username   = req.Email,
        Password   = BCrypt.Net.BCrypt.HashPassword(req.Password),
        Plan       = req.Plan,
        CreatedAt  = DateTime.Now
    };
    _db.users.Add(user);
    _db.SaveChanges();

    return Json(new { success = true, message = "Create account success!" });
    }
    catch (Exception ex)
    {
    return StatusCode(200, new
    {
        success = false,
        message = "❌ " + ex.Message,
        inner   = ex.InnerException?.Message ?? "",
        where   = ex.StackTrace?.Split('\n').FirstOrDefault()?.Trim() ?? ""
    });
    }

    }
}