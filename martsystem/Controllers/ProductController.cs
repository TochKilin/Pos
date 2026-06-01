using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using martsystem.Models;
using martsystem.Data;
using Microsoft.EntityFrameworkCore;

namespace martsystem.Controllers
{
public class ProductController : Controller
{
    private readonly Connection _context;

    public ProductController(Connection context)
    {
        _context = context;
    }

    private int? GetBusinessId()
    {
        var id = HttpContext.Session.GetString("BusinessId");
        return int.TryParse(id, out int result) ? result : null;
    }

    public IActionResult Product()
    {
        return View();
    }

   public IActionResult GetAll()
    {
    var businessId = GetBusinessId();
    if (businessId == null)
        return Json(new { success = false, message = "Session expired" });
    var data = _context.products
    .Where(p => p.BusinessId == businessId.Value)
    .Select(p => new
    {
        p.Id,
        p.product_name,
        p.price,
        p.category_id,
        p.stock_quantity,
        p.barcode,
        p.unit,
        p.description,
        p.product_image,
        p.status,
        category_name = _context.ProductTemplates
            .Where(c => c.Id == p.category_id)
            .Select(c => c.TemplateName)
            .FirstOrDefault()
    })
    .ToList();
    return Json(data);
    }

    [HttpGet]
    public IActionResult GetCategories()
    {
    var data = _context.ProductTemplates
    .Select(c => new
    {
        id = c.Id,
        templateName = c.TemplateName
    })
    .ToList();
    return Json(data);
    }

   [HttpPost]
    public IActionResult Create(ProductModel model, IFormFile image)
    {
    try
    {
    if (image != null && image.Length > 0)
    {
        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
        string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/image");

        if (!Directory.Exists(path)) Directory.CreateDirectory(path);

        string filePath = Path.Combine(path, fileName);
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            image.CopyTo(stream);
        }

        model.product_image = fileName;
    }
    model.status = int.TryParse(Request.Form["status"], out int s) ? s : 0;
    model.created_at = DateTime.Now;
    model.BusinessId = GetBusinessId() ?? 0;
    _context.products.Add(model);
    _context.SaveChanges();
    return Json(new { success = true });
    }
    catch (Exception ex)
    {
        return Json(new { success = false, message = ex.Message });
    }
    }


   [HttpGet]
    public IActionResult GetById(int id)
    {
        var businessId = GetBusinessId();
        if (businessId == null)
            return Json(new { success = false });
        var p = _context.products
            .FirstOrDefault(x => x.Id == id && x.BusinessId == businessId.Value);

        if (p == null)
            return Json(new { success = false });
        return Json(p);
    }

    [HttpGet]
    public IActionResult GetByCategory(int id)
    {
    var businessId = GetBusinessId();
    if (businessId == null)
        return Json(new { success = false });
    var data = _context.products
    .Where(p => p.category_id == id && p.BusinessId == businessId.Value)
    .Select(p => new {
        p.Id,
        p.product_name,
        p.price,
        p.product_image,
        p.stock_quantity,
        p.unit,
        p.barcode,
        p.status
    })
    .ToList();
    return Json(data);
    }

    [HttpPost]
    public IActionResult Update(ProductModel model, IFormFile image)
    {
    try
    {
    var businessId = GetBusinessId();
    if (businessId == null)
        return Json(new { success = false, message = "Session expired" });
    var product = _context.products.FirstOrDefault(x =>
        x.Id == model.Id &&
        x.BusinessId == businessId.Value
    );
    if (product == null)
        return Json(new { success = false, message = "Not found" });
    product.product_name = model.product_name;
    product.price = model.price;
    product.category_id = model.category_id;
    product.stock_quantity = model.stock_quantity;
    product.unit = model.unit;
    product.description = model.description;
    product.status = model.status;
    if (image != null && image.Length > 0)
    {
        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
        string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/image");
        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);
        string filePath = Path.Combine(path, fileName);
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            image.CopyTo(stream);
        }
        product.product_image = fileName;
    }
    _context.SaveChanges();
    return Json(new { success = true });
    }
    catch (Exception ex)
    {
        return Json(new { success = false, message = ex.Message });
    }
    }

   [HttpPost]
    public IActionResult Delete(int id)
    {
    var businessId = GetBusinessId();
    if (businessId == null)
        return Json(new { success = false });
    var product = _context.products
        .FirstOrDefault(x => x.Id == id && x.BusinessId == businessId.Value);
    if (product == null)
        return Json(new { success = false, message = "Not found" });
    _context.products.Remove(product);
    _context.SaveChanges();
    return Json(new { success = true });
    }
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }

   [HttpGet]
    public IActionResult Search(string q)
    {
    var businessId = GetBusinessId();
    if (businessId == null)
        return Json(new { success = false, message = "Session expired" });
    if (string.IsNullOrWhiteSpace(q))
        return Json(new List<object>());
    q = q.Trim().ToLower();
    var result = _context.products
        .Where(p =>
            p.BusinessId == businessId.Value &&
            p.product_name != null &&
            p.product_name.ToLower().Contains(q)
        )
        .Select(p => new
        {
            id = p.Id,
            product_name = p.product_name,
            price = p.price,
            unit = p.unit, 
            product_image = p.product_image
        })
        .ToList();
    return Json(result);
    }
    }

 
}