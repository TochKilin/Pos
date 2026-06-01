using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using martsystem.Data;
using martsystem.Models;
using System.Diagnostics;

namespace martsystem.Controllers;

public class PromotionController : Controller
{

    public IActionResult Promotion()
    {
        return View();
    }

    private readonly Connection _context;

    public PromotionController(Connection context)
    {
        _context = context;
    }

    private int? GetBusinessId()
    {
        var id = HttpContext.Session.GetString("BusinessId");
        return int.TryParse(id, out int result) ? result : null;
    }

    [HttpGet]
    public IActionResult GetPromotionProducts()
    {
    var businessId = GetBusinessId();

    if (businessId == null)
    {
        return Json(new { success = false, message = "Session expired" });
    }
    var data = (
    from p in _context.Promotions
    join pp in _context.PromotionProducts
        on p.Id equals pp.PromotionId into ppp
    from pp in ppp.DefaultIfEmpty()
    join pr in _context.products
        on pp.ProductId equals pr.Id into prr
    from pr in prr.DefaultIfEmpty()

    where p.business_id == businessId
    select new
    {
        promotion = p.Name,
        product = pr != null ? pr.product_name : "",
        price = pr != null ? pr.price : 0,
        type = p.Type,
        value = p.Value
    }
    ).ToList();

    return Json(new
    {
        success = true,
        data = data
    });
    }

    [HttpPost]
    public IActionResult CreatePromotion(
    string name,
    string type,
    decimal value,
    decimal minOrder,
    DateTime startDate,
    DateTime endDate)
    {
    var businessId = GetBusinessId();

    if (businessId == null)
    {
        return Json(new { success = false, message = "Session expired" });
    }
    var promo = new Promotion
    {
        Name = name,
        Type = type,
        Value = value,
        Min_Order = minOrder,
        Start_Date = startDate,
        End_Date = endDate,
        Status = 1,
        Created_At = DateTime.Now,
        business_id = businessId  
    };
    _context.Promotions.Add(promo);
    _context.SaveChanges();

    return Json(new { success = true, message = "Promotion created successfully" });
    }

    [HttpGet]
    public IActionResult GetPromotions()
    {
    try
    {
    var businessId = GetBusinessId();
    if (businessId == null)
    {
        return Json(new { success = false, message = "Session expired" });
    }

    var data = _context.Promotions
    .Where(p => p.business_id == businessId)
    .Select(p => new
    {
        id = p.Id,
        name = p.Name,
        type = p.Type,
        value = p.Value,
        startDate = p.Start_Date.HasValue
        ? p.Start_Date.Value.ToString("yyyy-MM-dd")
        : "",
        endDate = p.End_Date.HasValue
        ? p.End_Date.Value.ToString("yyyy-MM-dd")
        : "",

        status = p.Status
    })
    .ToList();
    return Json(new { success = true, data });
    }
    catch (Exception ex)
    {
        return Json(new { success = false, message = ex.Message });
    }
    }

    [HttpGet]
    public IActionResult GetPromotionById(int id)
    {
    var data = _context.Promotions
    .Where(x => x.Id == id)
    .Select(x => new
    {
        id = x.Id,
        name = x.Name,
        type = x.Type,
        value = x.Value,
        min_Order = x.Min_Order,
        start_Date = x.Start_Date,
        end_Date = x.End_Date
    })
    .FirstOrDefault();
    if (data == null)
        return NotFound();

    return Ok(data);
    }

    [HttpPost]
    public IActionResult UpdatePromotion(Promotion model)
    {
    var businessId = GetBusinessId();
    if (businessId == null)
        return Json(new { success = false, message = "Session expired" });
    var data = _context.Promotions
        .FirstOrDefault(x => x.Id == model.Id && x.business_id == businessId);
    if (data == null)
        return Json(new { success = false, message = "Promotion not found" });
    data.Name = model.Name;
    data.Type = model.Type;
    data.Value = model.Value;
    data.Min_Order = model.Min_Order;
    data.Start_Date = model.Start_Date;
    data.End_Date = model.End_Date;
    _context.SaveChanges();
    return Json(new { success = true });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    
    [HttpPost]
    public IActionResult DeletePromotion(int id)
    {
    var businessId = GetBusinessId();
    if (businessId == null)
        return Json(new { success = false, message = "Session expired" });
    var promo = _context.Promotions
        .FirstOrDefault(x => x.Id == id && x.business_id == businessId);
    if (promo == null)
        return Json(new { success = false, message = "Promotion not found" });
    _context.Promotions.Remove(promo);
    _context.SaveChanges();
    return Json(new { success = true, message = "Deleted successfully" });
    }
}
