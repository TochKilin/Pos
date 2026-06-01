using Microsoft.AspNetCore.Mvc;
using martsystem.Data;
namespace martsystem.Controllers;


[Route("")]
public class LoginController : Controller
{
    private readonly Connection _db;
    public LoginController(Connection db)
    {
        _db = db;
    }
    [HttpGet("")]
    public IActionResult Login()
    {
        if (HttpContext.Session.GetString("UserId") != null)
            return RedirectToAction("Home", "Index");
        return View();
    }

    [HttpPost("Submit")]
public IActionResult Submit([FromForm] string email, [FromForm] string password)
{
    if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        return Json(new { success = false, message = "សូមបំពេញ Email និង Password។" });

    var user = _db.users.FirstOrDefault(u => u.Email == email);
    if (user == null)
        return Json(new { success = false, message = "Email មិនត្រឹមត្រូវ" });

    bool valid = BCrypt.Net.BCrypt.Verify(password, user.Password);
    if (!valid)
        return Json(new { success = false, message = "Password មិនត្រឹមត្រូវ។" });

    // --- ចំណុចសំខាន់៖ ទាញយកទិន្នន័យពី Table businesses ---
    var business = _db.businesses.FirstOrDefault(b => b.Id == user.BusinessId);
    
    // បើមានឈ្មោះខ្មែរ ប្រើឈ្មោះខ្មែរ បើអត់ទេប្រើឈ្មោះអង់គ្លេស
    string businessName = business?.NameKh ?? business?.NameEn ?? "Mart System";
    
    // ទាញយក LogoPath ពី Model
    string businessLogo = business?.LogoPath ?? "/images/default-logo.png";
    // --------------------------------------------------

    HttpContext.Session.SetString("UserId",     user.Id.ToString());
    HttpContext.Session.SetString("UserName",   user.FirstName + " " + user.LastName);
    HttpContext.Session.SetString("UserEmail",  user.Email);
    HttpContext.Session.SetString("BusinessId", user.BusinessId.ToString());
    
    // រក្សាទុកក្នុង Session ដើម្បីប្រើក្នុង Layout
    HttpContext.Session.SetString("BusinessName", businessName);
    HttpContext.Session.SetString("BusinessLogo", businessLogo);

    HttpContext.Session.SetString("Plan", user.Plan ?? "basic");

    return Json(new { success = true, redirect = "/Home/Index" });
}

    [HttpGet("Logout")]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login", "Login");
    }
}