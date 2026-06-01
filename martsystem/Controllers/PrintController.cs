using Microsoft.AspNetCore.Mvc;
using martsystem.Data;
using martsystem.Models;

namespace martsystem.Controllers
{
    public class PrintController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult Print() => View();
    }
    }

    namespace martsystem.Controllers
    {
        [ApiController]
        [Route("api/printer")]
        public class PrinterApiController : ControllerBase
        {
            private readonly Connection _context;
            public PrinterApiController(Connection context)
            {
                _context = context;
            }

            [HttpGet("get")]
            public IActionResult Get()
            {
                var data = _context.printer_settings.FirstOrDefault();
                return Ok(data);
            }

            [HttpPost("save")]
            public IActionResult Save([FromBody] PrintModel model)
            {
            if (model == null)
                return BadRequest(new { message = "Data is fails!" });

            try
            {
            var old = _context.printer_settings.FirstOrDefault();

            if (old == null)
            {
                _context.printer_settings.Add(model);
            }
            else
            {
                old.printer_name = model.printer_name;
                old.printer_type = model.printer_type;
                old.paper_size   = model.paper_size;
                old.connection   = model.connection;
                old.store_name   = model.store_name;
                old.footer       = model.footer;
                old.header       = model.header;
            }

            _context.SaveChanges();
            return Ok(new { message = "save success!" });
            }
            catch (Exception ex)
            {
            return StatusCode(500, new { 
                message = ex.Message,
                inner   = ex.InnerException?.Message
            });
            }
            }
        }
}