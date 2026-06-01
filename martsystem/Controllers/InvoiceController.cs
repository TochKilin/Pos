using Microsoft.AspNetCore.Mvc;
using martsystem.Data;
using martsystem.Models;
using ClosedXML.Excel;

namespace martsystem.Controllers;

[Route("[controller]")]
public class InvoiceController : Controller
{
    private readonly Connection _context;

    public InvoiceController(Connection context)
    {
        _context = context;
    }

    private int? GetBusinessId()
    {
        var id = HttpContext.Session.GetString("BusinessId");
        return int.TryParse(id, out int result) ? result : null;
    }

    [HttpPost("SaveInvoice")]
    public IActionResult SaveInvoice([FromBody] Invoice model)
    {
    try 
    {
    var bId = GetBusinessId();
    if (bId == null) return BadRequest(new { success = false, message = "Session expired. Please login again." });
    int currentBusinessId = bId.Value; 
    string newInvoiceNo = "INV-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
    var invoice = new Invoice
    {
        InvoiceNo = newInvoiceNo,
        Subtotal = model.Subtotal,
        Discount = model.Discount,
        Tax = model.Tax,
        Total = model.Total,
        Cash = model.Cash,
        ChangeAmount = model.ChangeAmount,
        CreatedAt = DateTime.Now,
        business_id = currentBusinessId
    };
    _context.Invoices.Add(invoice);
    _context.SaveChanges(); 
    foreach (var item in model.InvoiceDetails)
    {
        var detail = new InvoiceDetail
        {
            InvoiceId = invoice.Id, 
            ProductId = item.ProductId,
            ProductName = item.ProductName,
            Price = item.Price,
            Qty = item.Qty,
            Total = item.Total,
            business_id = currentBusinessId
        };
        _context.InvoiceDetails.Add(detail);
    }
    _context.SaveChanges();
    return Ok(new { success = true, message = "រក្សាទុកជោគជ័យ!", invoiceNo = newInvoiceNo });
    }
    catch (Exception ex)
    {
        return BadRequest(new { success = false, message = ex.InnerException?.Message ?? ex.Message });
    }
    }

    [HttpGet("ExportMonthlyReport")]
    public IActionResult ExportMonthlyReport(int month, int year)
    {
        var bId = GetBusinessId();
        if (bId == null) return RedirectToAction("Login", "Login");
        int currentBusinessId = bId.Value;
        var data = _context.Invoices
            .Where(i => i.business_id == currentBusinessId && i.CreatedAt.Month == month && i.CreatedAt.Year == year)
            .ToList();
        if (!data.Any()) return Content("<script>alert('គ្មានទិន្នន័យ!'); window.history.back();</script>", "text/html");
        var bestSellers = _context.InvoiceDetails
            .Where(id => id.business_id == currentBusinessId && id.Invoice.CreatedAt.Month == month && id.Invoice.CreatedAt.Year == year)
            .GroupBy(id => id.ProductName)
            .Select(g => new {
                ProductName = g.Key,
                TotalQty = g.Sum(x => x.Qty),
                TotalRevenue = g.Sum(x => x.Total)
            })
            .OrderByDescending(x => x.TotalQty)
            .ToList();
        using (var workbook = new XLWorkbook())
        {
            var ws1 = workbook.Worksheets.Add("Monthly Report");
            ws1.Cell("A1").Value = "📊 របាយការណ៍សង្ខេប";
            ws1.Range("A1:B1").Merge().Style.Font.SetBold(true).Font.SetFontSize(12);

            if (bestSellers.Any()) {
                var top = bestSellers.First();
                ws1.Cell("A2").Value = "🏆 ទំនិញលក់ដាច់បំផុត:";
                ws1.Cell("B2").Value = $"{top.ProductName} (លក់បាន {top.TotalQty})";
                ws1.Cell("B2").Style.Font.SetBold(true).Font.SetFontColor(XLColor.Red);
            }
            string[] headers = { "Invoice No", "Date", "Subtotal", "Discount", "Tax", "Total" };
            for (int i = 0; i < headers.Length; i++) {
                var cell = ws1.Cell(5, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.SetBold(true).Fill.SetBackgroundColor(XLColor.FromHtml("#4472C4")).Font.SetFontColor(XLColor.White);
            }
            int currentRow = 6;
            foreach (var inv in data) {
                ws1.Cell(currentRow, 1).Value = inv.InvoiceNo;
                ws1.Cell(currentRow, 2).Value = inv.CreatedAt.ToString("yyyy-MM-dd HH:mm");
                ws1.Cell(currentRow, 3).Value = inv.Subtotal;
                ws1.Cell(currentRow, 4).Value = inv.Discount;
                ws1.Cell(currentRow, 5).Value = inv.Tax;
                ws1.Cell(currentRow, 6).Value = inv.Total;
                currentRow++;
            }
            var ws2 = workbook.Worksheets.Add("Best Sellers Detail");
            ws2.Cell("A1").Value = "ចំណាត់ថ្នាក់ទំនិញលក់ដាច់";
            ws2.Range("A1:C1").Merge().Style.Font.SetBold(true);
            ws2.Cell(3, 1).Value = "Rank";
            ws2.Cell(3, 2).Value = "Product Name";
            ws2.Cell(3, 3).Value = "Qty Sold";
            ws2.Range("A3:C3").Style.Font.SetBold(true).Fill.SetBackgroundColor(XLColor.Green).Font.SetFontColor(XLColor.White);
            int sRow = 4;
            for (int i = 0; i < bestSellers.Count; i++) {
                ws2.Cell(sRow, 1).Value = i + 1;
                ws2.Cell(sRow, 2).Value = bestSellers[i].ProductName;
                ws2.Cell(sRow, 3).Value = bestSellers[i].TotalQty;
                sRow++;
            }
            ws1.Columns().AdjustToContents();
            ws2.Columns().AdjustToContents();
            using (var stream = new MemoryStream()) {
                workbook.SaveAs(stream);
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Report_{month}_{year}.xlsx");
            }
        }
    }
    [HttpGet("Index")]
    public IActionResult Index()
    {
        var bId = GetBusinessId();
        if (bId == null) return RedirectToAction("Login", "Login");
        
        int currentBusinessId = bId.Value;
        var invoices = _context.Invoices
            .Where(i => i.business_id == currentBusinessId)
            .OrderByDescending(i => i.CreatedAt)
            .ToList();

        return View(invoices);
    }

}