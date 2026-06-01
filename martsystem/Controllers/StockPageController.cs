using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using martsystem.Data;
using martsystem.Models;
using System.Diagnostics;
using ClosedXML.Excel;
using System.IO;

namespace martsystem.Controllers;

public class StockPageController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    
    public IActionResult StockPage()
    {
        return View();
    }


    private readonly Connection _context;


    public StockPageController(Connection context)
    {
            _context = context;
    }


    private int? GetBusinessId()
    {
        var id = HttpContext.Session.GetString("BusinessId");
        return int.TryParse(id, out int result) ? result : null;
    }

    [HttpPost]
    public IActionResult SaveStockIn([FromBody] StockinModel model)
    {
        if (model == null || model.quantity <= 0)
            return BadRequest(new { success = false, message = "ទិន្នន័យមិនត្រឹមត្រូវ" });
        var bid = GetBusinessId();
        if (bid == null) return Json(new { success = false, message = "Session expired" });
        using (var transaction = _context.Database.BeginTransaction())
        {
            try
            {
                model.business_id = bid.Value;
                model.total_cost = model.quantity * model.cost_price;
                model.created_at = DateTime.Now;
                if (model.date_received == DateTime.MinValue) 
                    model.date_received = DateTime.Now;
                _context.stock_in.Add(model);
                var product = _context.products.FirstOrDefault(p => p.Id == model.product_id && p.BusinessId == bid.Value);
                if (product != null)
                {
                    product.stock_quantity += model.quantity;
                    _context.products.Update(product);
                }
                else
                {
                    return Json(new { success = false, message = "រកមិនឃើញផលិតផលក្នុង Table products ឡើយ!" });
                }
                _context.SaveChanges();
                transaction.Commit();
                return Ok(new { success = true, message = "រក្សាទុកប្រវត្តិស្តុក និងបច្ចុប្បន្នភាពចំនួនផលិតផលជោគជ័យ!" });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, new { success = false, message = "Error: " + (ex.InnerException?.Message ?? ex.Message) });
            }
        }
    }

    public IActionResult GetStock()
    {
    try
    {
    var businessId = GetBusinessId();
    if (businessId == null) return BadRequest(new { success = false, message = "Session expired" });
    int bid = businessId.Value;
    var data = _context.products
    .Where(p => p.BusinessId == bid)
    .Select(p => new
    {
        id = p.Id,
        name = p.product_name,
        category = _context.ProductTemplates
            .Where(c => c.Id == p.category_id)
            .Select(c => c.TemplateName)
            .FirstOrDefault() ?? "N/A",
        stock = p.stock_quantity, 
        minStock = p.min_stock,
        status = p.stock_quantity <= 0 ? "inactive" : 
        p.stock_quantity <= p.min_stock ? "low-stock" : "active"
    })
    .ToList();
    return Json(new { success = true, data });
    }
    catch (Exception ex)
    {
        return StatusCode(500, new { success = false, message = ex.Message });
    }
    }

    [HttpGet]
    public IActionResult GetSuppliers()
    {
    try
    {
    var businessId = GetBusinessId();
    if (businessId == null)
    {
        return BadRequest(new { success = false, message = "Session expired" });
    }
    var bid = businessId.Value;
    var list = _context.suppliers
        .Select(s => new { s.Id, s.name })
        .ToList();

    return Json(list);
    }
    catch (Exception ex)
    {
        return StatusCode(500, new { success = false, message = ex.Message });
    }
    }


   [HttpPost]
    public IActionResult UpdateStock([FromBody] StockUpdateDto model)
    {
    var bid = GetBusinessId();
    if (bid == null) return Json(new { success = false, message = "Session expired" });
    var product = _context.products.FirstOrDefault(p => p.Id == model.Id && p.BusinessId == bid);
    if (product != null)
    {
        product.stock_quantity = model.Stock; 
        product.min_stock = model.MinStock;
        product.status = model.Status;
        _context.SaveChanges();
        return Json(new { success = true });
    }
    return Json(new { success = false, message = "no data!" });
    }


    [HttpGet]
    public IActionResult GetCategories()
    {
    var businessId = GetBusinessId();
    if (businessId == null)
    {
        return BadRequest(new { success = false, message = "Session expired" });
    }
    var categories = _context.ProductTemplates
        .Where(c => c.business_id == businessId.Value)
        .Select(c => new { id = c.Id, name = c.TemplateName })
        .ToList();
    return Json(categories);
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpGet]
    public async Task<IActionResult> GetDailySalesCount()
    {
        try
        {
            var today = DateTime.Today;
            var count = await _context.Invoices
                .Where(i => i.CreatedAt >= today)
                .CountAsync(); 
            return Json(new { success = true, count = count });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpGet]
    [Route("StockPage/ExportToExcel")]
    public async Task<IActionResult> ExportToExcel(string type)
    {
        var bid = GetBusinessId();
        if (bid == null) return RedirectToAction("Index", "Login");

    var today = DateTime.Today;
    DateTime startDate = type?.ToLower() switch
    {
        "day" => today,
        "weekly" => today.AddDays(-7),
        "month" => new DateTime(today.Year, today.Month, 1),
        _ => today
    };
        var stockData = await (from s in _context.stock_in
        join p in _context.products on s.product_id equals p.Id
        where s.business_id == bid.Value && s.created_at >= startDate
        select new {
        s.Id,
        ProductName = p.product_name,
        s.quantity,
        s.cost_price,
        s.total_cost,
        s.invoice_no,
        Date = s.created_at.ToString("yyyy-MM-dd HH:mm")
    }).ToListAsync();
        var salesData = await (from id in _context.InvoiceDetails
        join i in _context.Invoices on id.InvoiceId equals i.Id
        join p in _context.products on id.ProductId equals p.Id
        where i.business_id == bid.Value && i.CreatedAt >= today
        group id by new { p.product_name, id.Price } into g
        select new {
        ProductName = g.Key.product_name,
        QtySold = g.Sum(x => x.Qty),
        Price = g.Key.Price,
        SubTotal = g.Sum(x => x.Qty * x.Price)
        }).ToListAsync();
        using var workbook = new XLWorkbook();
        var ws1 = workbook.Worksheets.Add("Stock In History");
        ws1.Cell("A1").Value = $"STOCK INVENTORY REPORT ({type?.ToUpper()})";
        ws1.Range("A1:G1").Merge().Style.Font.SetBold().Font.SetFontSize(14).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        ws1.Cell("A2").Value = $"Export Date: {DateTime.Now:yyyy-MM-dd HH:mm}";

        string[] headers = { "ID", "Product Name", "Qty In", "Cost ($)", "Total ($)", "Invoice No", "Date" };
        for (int i = 0; i < headers.Length; i++) {
        var cell = ws1.Cell(4, i + 1);
        cell.Value = headers[i];
        cell.Style.Font.Bold = true;
        cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
        cell.Style.Font.FontColor = XLColor.White;
        }
    int row = 5;
        foreach (var item in stockData) {
        ws1.Cell(row, 1).Value = item.Id;
        ws1.Cell(row, 2).Value = item.ProductName;
        ws1.Cell(row, 3).Value = item.quantity;
        ws1.Cell(row, 4).Value = item.cost_price;
        ws1.Cell(row, 5).Value = item.total_cost;
        ws1.Cell(row, 6).Value = item.invoice_no;
        ws1.Cell(row, 7).Value = item.Date;
        row++;
    }
    ws1.Columns().AdjustToContents();
    var ws2 = workbook.Worksheets.Add("Today's Sales Summary");
    ws2.Cell("A1").Value = "DAILY SALES RECORD (TODAY)";
    ws2.Range("A1:D1").Merge().Style.Font.SetBold().Font.SetFontSize(14).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

    string[] sHeaders = { "Product Name", "Qty Sold", "Price ($)", "SubTotal ($)" };
        for (int i = 0; i < sHeaders.Length; i++) {
        ws2.Cell(3, i + 1).Value = sHeaders[i];
        ws2.Cell(3, i + 1).Style.Font.Bold = true;
        ws2.Cell(3, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#27AE60");
        ws2.Cell(3, i + 1).Style.Font.FontColor = XLColor.White;
    }
    int sRow = 4;
        foreach (var s in salesData) {
        ws2.Cell(sRow, 1).Value = s.ProductName;
        ws2.Cell(sRow, 2).Value = s.QtySold;
        ws2.Cell(sRow, 3).Value = s.Price;
        ws2.Cell(sRow, 4).Value = s.SubTotal;
        sRow++;
    }
    ws2.Columns().AdjustToContents();
    using var stream = new MemoryStream();
    workbook.SaveAs(stream);
    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Report_{DateTime.Now:yyyyMMdd}.xlsx");
    }
    
}
