using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using martsystem.Data;
using martsystem.Models;

namespace martsystem.Controllers
{
    [Route("Suplier")]
    public class SuplierController : Controller
    {
        private readonly Connection _context;
        public SuplierController(Connection context)
        {
            _context = context;
        }

        public IActionResult Suplier()
        {
            return View();
        }

        [HttpGet]
        [Route("GetAll")]
        public async Task<JsonResult> GetAll()
        {
            var businessIdStr = HttpContext.Session.GetString("BusinessId");
            if (string.IsNullOrEmpty(businessIdStr)) return Json(new List<SupplierModel>());
            int businessId = int.Parse(businessIdStr);
            var data = await _context.suppliers
                .Where(s => s.business_id == businessId)
                .OrderByDescending(s => s.Id)
                .ToListAsync();
            return Json(data);
        }

        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> Create(SupplierModel model)
        {
            var businessIdStr = HttpContext.Session.GetString("BusinessId");
            if (string.IsNullOrEmpty(businessIdStr)) 
                return Json(new { success = false, message = "Session Expired! សូម Login ម្តងទៀត" });
            model.business_id = int.Parse(businessIdStr);
            model.created_at = DateTime.Now;
            if (string.IsNullOrEmpty(model.name))
            {
                return Json(new { success = false, message = "សូមបញ្ចូលឈ្មោះអ្នកផ្គត់ផ្គង់" });
            }
            _context.suppliers.Add(model);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "រក្សាទុកបានជោគជ័យ!" });
        }

        [HttpGet]
        [Route("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _context.suppliers.FindAsync(id);
            if (data == null) return NotFound();
            return Json(data);
        }

        [HttpPost]
        [Route("Update")]
        public async Task<IActionResult> Update(SupplierModel model)
        {
            if (ModelState.IsValid)
            {
                var existing = await _context.suppliers.FindAsync(model.Id);
                if (existing == null) return Json(new { success = false, message = "រកមិនឃើញទិន្នន័យ!" });
                existing.name = model.name;
                existing.phone = model.phone;
                existing.email = model.email;
                existing.address = model.address;
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "កែសម្រួលរួចរាល់!" });
            }
            return Json(new { success = false });
        }

        [HttpPost]
        [Route("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.suppliers.FindAsync(id);
            if (data != null)
            {
                _context.suppliers.Remove(data);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "លុបបានជោគជ័យ!" });
            }
            return Json(new { success = false, message = "រកមិនឃើញទិន្នន័យ!" });
        }
    }
}