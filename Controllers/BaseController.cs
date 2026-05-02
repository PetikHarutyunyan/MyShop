using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class BaseController : Controller
{
    private readonly CartService _cart;

    public BaseController(CartService cart)
    {
        _cart = cart;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        ViewBag.CartCount = _cart.Count();
        base.OnActionExecuting(context);
    }
}