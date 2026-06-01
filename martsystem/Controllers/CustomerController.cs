using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using martsystem.Data;
using martsystem.Models;


namespace martsystem.Controllers
{
    [Route("Customer")]
    public class CustomerController : Controller
    {
        private readonly Connection _context;
        public CustomerController(Connection context)
        {
            _context = context;
        }
        public IActionResult Customer()
        {
            return View();
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
        try 
        {
        var data = _context.Customers
        .Select(c => new {
            id = c.Id,
            name = c.Name,
            phone = c.Phone,
            createdAt = c.CreatedAt,
            email = c.Email ?? "N/A", 
            address = c.Address ?? "N/A",
            status = c.Status
        })
        .ToList();
        return Json(new { success = true, data = data }); 
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
        }
        [HttpPost("Create")]
        public IActionResult Create(CustomerModel model)
        {
            _context.Customers.Add(model);
            _context.SaveChanges();
            return Json(new { success = true });
        }

        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer == null) return Json(new { success = false, message = "រកមិនឃើញឡើយ" });
            return Json(new { success = true, data = customer });
        }

        [HttpPost("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer == null) return Json(new { success = false });
            _context.Customers.Remove(customer);
            _context.SaveChanges();
            return Json(new { success = true });
        }

        [HttpPost("Update")]
        public IActionResult Update(CustomerModel model)
        {
            var customer = _context.Customers.Find(model.Id);
            if (customer == null)
                return Json(new { success = false, message = "រកមិនឃើញទិន្នន័យសម្រាប់កែប្រែទេ" });
            customer.Name = model.Name;
            customer.Phone = model.Phone;
            customer.Email = model.Email;
            customer.Address = model.Address;
            customer.Status = model.Status;
            _context.SaveChanges();
            return Json(new { success = true });
        }
    }
}
