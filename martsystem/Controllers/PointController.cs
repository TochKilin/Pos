using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using martsystem.Data;
using martsystem.Models;

namespace martsystem.Controllers;
 [Route("Point")]
public class PointController : Controller
{
    public IActionResult Point()
    {
        return View();
    }
    private readonly Connection _context;

    public PointController(Connection context)
    {
        _context = context;
    }

    private int? GetBusinessId()
    {
        var id = HttpContext.Session.GetString("BusinessId");
        return int.TryParse(id, out int result) ? result : null;
    }

    [HttpGet("GetAll")]
    public IActionResult GetAll()
    {
    try
    {
    var businessId = GetBusinessId();
    if (businessId == null)
    {
        return Json(new { success = false, message = "Session expired" });
    }
    var data = (
        from p in _context.Points
        join c in _context.Customers
            on p.CustomerId equals c.Id
        where p.business_id == businessId
        select new
        {
            id = p.Id,
            customer = c.Name,
            phone = c.Phone,
            totalPoint = p.TotalPoint,
            totalSpent = p.TotalSpent,
            status = p.Status
        }
    ).ToList();
    return Json(new
    {
        success = true,
        data = data
    });
    }
    catch (Exception ex)
    {
        return Json(new
        {
            success = false,
            message = ex.Message
        });
     }
    }

    [HttpPost("Create")]
    public IActionResult Create(PointModel model)
    {
    try
    {
    var businessId = GetBusinessId();
    if (businessId == null)
    {
        return Json(new { success = false, message = "Session expired" });
    }
    model.business_id = businessId;
    model.CreatedAt = DateTime.Now; 
    _context.Points.Add(model);
    _context.SaveChanges();
    return Json(new { success = true });
    }
    catch (Exception ex)
    {
        return Json(new { success = false, message = ex.Message });
    }
    }


    [HttpPost("Delete/{id}")]
    public IActionResult Delete(int id)
    {
    try
    {
        var data = _context.Points.Find(id);
        if (data == null)
            return Json(new { success = false, message = "Not found" });
        _context.Points.Remove(data);
        _context.SaveChanges();
        return Json(new { success = true });
    }
    catch (Exception ex)
    {
        return Json(new { success = false, message = ex.Message });
    }
    }

    [HttpPost("Edit")]
    public IActionResult Edit(PointModel model)
    {
    var businessId = GetBusinessId();
    if (businessId == null)
        return Json(new { success = false, message = "Session expired" });
    var data = _context.Points
        .FirstOrDefault(x => x.Id == model.Id && x.business_id == businessId);
    if (data == null)
        return Json(new { success = false, message = "Not found" });
    data.CustomerId = model.CustomerId;
    data.TotalPoint = model.TotalPoint;
    data.TotalSpent = model.TotalSpent;
    data.Status = model.Status;
    _context.SaveChanges();
    return Json(new { success = true });
    }

    [HttpGet("GetById/{id}")]
    public IActionResult GetById(int id)
    {
    try
    {
    var data = (
        from p in _context.Points
        join c in _context.Customers
            on p.CustomerId equals c.Id
        where p.Id == id
        select new
        {
            id = p.Id,
            customerId = p.CustomerId,
            totalPoint = p.TotalPoint,
            totalSpent = p.TotalSpent,
            status = p.Status
        }
    ).FirstOrDefault();

    if (data == null)
    {
        return Json(new { success = false, message = "Not found" });
    }
    return Json(new { success = true, data });
    }
    catch (Exception ex)
    {
        return Json(new { success = false, message = ex.Message });
    }
    }


}
