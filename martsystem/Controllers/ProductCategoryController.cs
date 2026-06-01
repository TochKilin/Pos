using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using martsystem.Data;
using martsystem.Models;

namespace martsystem.Controllers
{
    public class ProductCategoryController : Controller
    {
        private readonly Connection _context;
        public ProductCategoryController(Connection context)
        {
            _context = context;
        }
        public IActionResult ProductCategory()
        {
            return View();
        }
        private int? GetBusinessId()
        {
            var id = HttpContext.Session.GetString("BusinessId");
            return int.TryParse(id, out int result) ? result : null;
        }
        [HttpGet]
        public async Task<IActionResult> GetTemplates()
        {
        try
        {
        var businessId = GetBusinessId();
        if (businessId == null)
        {
            return Json(new { error = "Session expired" });
        }
        var categories = await _context.ProductTemplates
            .Where(c => c.business_id == businessId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
        var result = categories.Select(c => new {
            id = c.Id,
            templateName = c.TemplateName ?? "",
            typeProduct = c.TypeProduct ?? "",
            customAttribute = c.CustomAttribute ?? "",
            image = c.Image ?? "",
            createdAt = c.CreatedAt,
            updatedAt = c.UpdatedAt
        });
        return Json(result);
        }
        catch (Exception ex)
        {
            return Json(new { error = ex.Message });
        }
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CategoryModel model)
        {
        try
        {
        var businessId = GetBusinessId();
        if (businessId == null)
        {
            return Json(new { success = false, message = "Session expired" });
        }
        model.business_id = businessId.Value;
        if (string.IsNullOrEmpty(model.TemplateName))
        {
            return Json(new { success = false, message = "TemplateName is empty" });
        }
        var image = Request.Form.Files.GetFile("image");
        if (image != null && image.Length > 0)
        {
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);
            var fileName = Guid.NewGuid() + Path.GetExtension(image.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }
            model.Image = "/uploads/" + fileName;
        }
        model.CreatedAt = DateTime.Now;
        model.UpdatedAt = DateTime.Now;
        _context.ProductTemplates.Add(model);
        await _context.SaveChangesAsync();
        return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Edit([FromForm] CategoryModel model)
        {
        try
        {

        var businessId = GetBusinessId();
        if (businessId == null)
        return Json(new { success = false, message = "Session expired" });
        var existing = await _context.ProductTemplates
        .FirstOrDefaultAsync(x => x.Id == model.Id && x.business_id == businessId);
            if (existing == null)
                return Json(new { success = false, message = "Not found" });
            if (!string.IsNullOrEmpty(model.TemplateName))
                existing.TemplateName = model.TemplateName;
            if (!string.IsNullOrEmpty(model.TypeProduct))
                existing.TypeProduct = model.TypeProduct;
            if (!string.IsNullOrEmpty(model.CustomAttribute))
                existing.CustomAttribute = model.CustomAttribute;
            if (model.category_id != null)
                existing.category_id = model.category_id;
            existing.UpdatedAt = DateTime.Now;
            var image = Request.Form.Files.GetFile("image");
            if (image != null && image.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }
                existing.Image = "/uploads/" + fileName;
            }
            await _context.SaveChangesAsync(); 
            return Json(new { success = true, data = existing });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
        }
        
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
        try
        {
            var businessId = GetBusinessId();
            if (businessId == null)
                return Json(new { success = false, message = "Session expired" });
            var template = await _context.ProductTemplates
                .FirstOrDefaultAsync(x => x.Id == id && x.business_id == businessId);
            if (template == null)
                return Json(new { success = false, message = "Not found" });
            if (!string.IsNullOrEmpty(template.Image))
            {
                string imgPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    template.Image.TrimStart('/')
                );
                if (System.IO.File.Exists(imgPath))
                    System.IO.File.Delete(imgPath);
            }
            _context.ProductTemplates.Remove(template);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
        var businessId = GetBusinessId();
        if (businessId == null)
        return Json(new { success = false, message = "Session expired" });
        var item = await _context.ProductTemplates
        .FirstOrDefaultAsync(x => x.Id == id && x.business_id == businessId);
        if (item == null)
        return Json(new { success = false, message = "Not found" });
        return Json(new {
            id = item.Id,
            templateName = item.TemplateName ?? "",
            typeProduct = item.TypeProduct ?? "",
            customAttribute = item.CustomAttribute ?? "",
            image = item.Image ?? ""
        });
        }

    }
}