using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using martsystem.Data;

public class BaseController : Controller
{
    protected readonly Connection _db;

    public BaseController(Connection db)
    {
        _db = db;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var businessId = HttpContext.Session.GetString("BusinessId");
        if (!string.IsNullOrEmpty(businessId))
        {
            var business = _db.businesses
                .FirstOrDefault(b => b.Id.ToString() == businessId);
            ViewBag.Logo = business?.LogoPath ?? "/image/default.png";
            ViewBag.Name = business?.NameEn ?? "No Name";
        }
        base.OnActionExecuting(context);
    }
}