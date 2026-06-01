using Microsoft.AspNetCore.Mvc;
using martsystem.Data;
using martsystem.Models;
using System.Linq;

namespace martsystem.Controllers;

[Route("[controller]/[action]")]
public class RecipeController : Controller
{
    private readonly Connection _context;

    public RecipeController(Connection context)
    {
        _context = context;
    }

    private int? GetBusinessId()
    {
        var id = HttpContext.Session.GetString("BusinessId");
        return int.TryParse(id, out int result) ? result : null;
    }

    [HttpGet]
    public JsonResult GetByProduct(int productId)
    {
        var busId = GetBusinessId();
        if (busId == null) return Json(new { success = false, message = "Session Expired" });
        var data = _context.Recipes
            .Where(r => r.ProductId == productId && r.business_id == busId)
            .Select(r => new {
                ingredientName = r.IngredientName,
                qtyPerUnit = r.QtyPerUnit
            })
            .ToList(); 
        return Json(data);
    }

    [HttpPost]
    public JsonResult Save([FromBody] RecipeRequest model)
    {
        try
        {
            var busId = GetBusinessId();
            if (busId == null) 
                return Json(new { success = false, message = "Enter again" });
            if (model == null || model.ProductId <= 0)
                return Json(new { success = false, message = "Data is false" });
            var oldData = _context.Recipes.Where(r => r.ProductId == model.ProductId && r.business_id == busId);
            _context.Recipes.RemoveRange(oldData);
            if (model.Ingredients != null)
            {
                foreach (var item in model.Ingredients)
                {
                    _context.Recipes.Add(new RecipeModel
                    {
                        ProductId = model.ProductId,
                        IngredientName = item.IngredientName,
                        QtyPerUnit = item.QtyPerUnit,
                        CostPerUnit = (decimal)item.CostPerUnit,
                        UnitName = "Unit",
                        business_id = busId.Value 
                    });
                }
            }

            _context.SaveChanges();
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
}

public class RecipeRequest {
    public int ProductId { get; set; }
    public List<IngredientItemModel> Ingredients { get; set; }
}

public class IngredientItemModel {
    public string IngredientName { get; set; }
    public double QtyPerUnit { get; set; }
    public double CostPerUnit { get; set; }
}