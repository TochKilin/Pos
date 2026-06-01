using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using martsystem.Models;
using martsystem.Data;

namespace martsystem.Controllers;

public class SettingController : Controller
{

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Setting()
    {
        return View();
    }

    private readonly Connection _context;

    public SettingController(Connection context)
    {
        _context = context;
    }

    private int? GetBusinessId()
    {
        var id = HttpContext.Session.GetString("BusinessId");
        return int.TryParse(id, out int result) ? result : null;
    }


    [HttpGet]
    public IActionResult GetSetting()
    {
    var businessId = GetBusinessId();
    if (businessId == null)
        return Json(new { success = false, message = "Session expired" });
    var setting = _context.Settings
        .FirstOrDefault(s => s.business_id == businessId);
    if (setting == null)
    {
        setting = _context.Settings
        .FirstOrDefault(s => s.business_id == 0); 
    }

    return Json(new
    {
        success = true,
        data = setting
    });
    }


    [HttpPost]
    public IActionResult SaveSetting([FromBody] SettingModel model)
    {
        var businessId = GetBusinessId();
        if (businessId == null)
            return Json(new { success = false, message = "Session expired" });
        var setting = _context.Settings.FirstOrDefault(s => s.business_id == businessId.Value);
        if (setting == null)
        {
            var newSetting = new SettingModel {
                business_id = businessId.Value,
                StoreName = model.StoreName,
                Currency = model.Currency,
                TaxRate = model.TaxRate,
                Language = model.Language,
                AdminPassword = model.AdminPassword 
            };
            _context.Settings.Add(newSetting);
        }
        else
        {
            setting.StoreName = model.StoreName;
            setting.Currency = model.Currency;
            setting.TaxRate = model.TaxRate;
            setting.Language = model.Language;
            setting.AdminPassword = model.AdminPassword;
            _context.Settings.Update(setting);
        }
        _context.SaveChanges();
        return Json(new { success = true, message = "Saved successfully!" });
    }


    [HttpPost]
    public IActionResult ChangePassword(string oldPassword, string newPassword)
    {
    var businessId = GetBusinessId();
    if (businessId == null)
        return Json(new { success = false });
    var user = _context.users
        .FirstOrDefault(x => x.BusinessId == businessId.Value);
    if (user == null)
        return Json(new { success = false, message = "User not found" });
    if (!BCrypt.Net.BCrypt.Verify(oldPassword, user.Password))
        return Json(new { success = false, message = "Old password incorrect" });
    user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
    _context.users.Update(user);
    _context.SaveChanges();
    return Json(new { success = true, message = "Password changed successfully" });
    }

    [HttpPost]
    public IActionResult UpdateBusinessLogo(IFormFile logo)
    {
        if (logo != null && logo.Length > 0)
        {
            try
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(logo.FileName);
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/image");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                string filePath = Path.Combine(path, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    logo.CopyTo(stream);
                }
                string finalPath = "/image/" + fileName;
                HttpContext.Session.SetString("BusinessLogo", finalPath);
                return Json(new { success = true, logoPath = finalPath });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        return Json(new { success = false, message = "No file selected" });
    }


}