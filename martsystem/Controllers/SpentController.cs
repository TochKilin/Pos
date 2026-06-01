using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using martsystem.Models;
using martsystem.Data;


namespace martsystem.Controllers;

public class SpentController : Controller
{   
    private readonly Connection _context;

    public SpentController(Connection context)
    {
        _context = context;
    }

    private int? GetBusinessId()
    {
        var id = HttpContext.Session.GetString("BusinessId");
        return int.TryParse(id, out int result) ? result : null;
    }

    public JsonResult GetAll()
    {
    var businessId = GetBusinessId();
    if (businessId == null)
    {
        return Json(new { success = false, message = "Session expired" });
    }
    var data = (
        from e in _context.expenses
        where e.business_id == businessId
        join u in _context.users
            on e.user_id equals u.Id into uj
        from u in uj.DefaultIfEmpty()
        join c in _context.ProductTemplates
            on e.category_id equals c.Id into cj
        from c in cj.DefaultIfEmpty()
        orderby e.Id descending
        select new
        {
            id = e.Id,
            title = e.title,
            amount = e.amount,
            category = c != null ? c.TemplateName : "N/A",
            note = e.note,
            user = u != null ? (u.FirstName + " " + u.LastName) : "Admin",
            created_at = e.created_at
        }
    )
    .AsEnumerable() 
    .Select(x => new
    {
        id = x.id,
        title = x.title,
        amount = x.amount,
        category = x.category,
        note = x.note,
        user = x.user,
        date = x.created_at.HasValue
            ? x.created_at.Value.ToString("yyyy-MM-dd")
            : ""
    })
    .ToList();

    return Json(new { success = true, data });
    }

    private int? GetUserId()
    {
        var id = HttpContext.Session.GetString("UserId");
        return int.TryParse(id, out int result) ? result : null;
    }

    public JsonResult Insert(SpentModel exp)
    {
    try
    {
        var businessId = GetBusinessId();
        var userId = GetUserId();
        if (businessId == null || userId == null)
        {
            return Json(new { success = false, error = "Session expired" });
        }
        var entity = new SpentModel
        {
            title = exp.title,
            amount = exp.amount,
            note = exp.note,
            category_id = exp.category_id,
            user_id = userId,
            business_id = businessId,
            created_at = DateTime.Now
        };
        _context.expenses.Add(entity);
        _context.SaveChanges();

        return Json(new { success = true });
    }
    catch (Exception ex)
    {
        return Json(new
        {
            success = false,
            error = ex.InnerException?.Message ?? ex.Message
        });
    }
    }

    [HttpGet]
    public IActionResult GetCategories()
    {
    var businessId = GetBusinessId();
    if (businessId == null)
    {
        return Json(new List<object>()); 
    }
    var data = _context.ProductTemplates
        .Where(x => x.business_id == businessId)
        .Select(x => new
        {
            id = x.Id,
            name = x.TemplateName
        })
        .ToList();
    return Json(data); 
    }
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Spent()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpPost]
    public JsonResult Update(SpentModel exp)
    {
    try
    {
        var businessId = GetBusinessId();
        var userId = GetUserId();
        if (businessId == null || userId == null)
        {
            return Json(new { success = false, error = "Session expired" });
        }
        var entity = _context.expenses
            .FirstOrDefault(x => x.Id == exp.Id && x.business_id == businessId);

        if (entity == null)
        {
            return Json(new { success = false, error = "Record not found" });
        }

        entity.title = exp.title;
        entity.amount = exp.amount;
        entity.note = exp.note;
        entity.category_id = exp.category_id;
        entity.user_id = userId;
        _context.SaveChanges();
        return Json(new { success = true });
    }
    catch (Exception ex)
    {
    return Json(new
    {
        success = false,
        error = ex.InnerException?.Message ?? ex.Message
    });
    }
    }

    [HttpPost]
    public JsonResult Delete(int id)
    {
    try
    {
        var businessId = GetBusinessId();
        if (businessId == null)
        {
            return Json(new { success = false, error = "Session expired" });
        }
        var entity = _context.expenses
            .FirstOrDefault(x => x.Id == id && x.business_id == businessId);
        if (entity == null)
        {
            return Json(new { success = false, error = "Record not found" });
        }
        _context.expenses.Remove(entity);
        _context.SaveChanges();
        return Json(new { success = true });
    }
    catch (Exception ex)
    {
        return Json(new
        {
            success = false,
            error = ex.InnerException?.Message ?? ex.Message
        });
    }
    }

    public JsonResult GetById(int id)
    {
    var businessId = GetBusinessId();
    if (businessId == null)
    {
        return Json(null);
    }
    var e = _context.expenses
        .FirstOrDefault(x => x.Id == id && x.business_id == businessId);
    if (e == null)
        return Json(null);
    return Json(new
    {
        e.Id,
        e.title,
        e.amount,
        e.category_id,
        e.note
    });
    }

    [HttpGet]
    public JsonResult GetAllIngredient()
    {
        var businessId = GetBusinessId();
        if (businessId == null)
        {
            return Json(new List<object>());
        }

        var data = _context.expenses
            .Where(e => e.business_id == businessId)
            .Select(e => new {
                id = e.Id,
                title = e.title,
                amount = e.amount
            })
            .ToList();
        return Json(data); 
    }





}
