using Microsoft.AspNetCore.Mvc;
using Ecommerc.Models;
namespace Ecommerc.Controllers
{
    public class ProductController : Controller
    {
        /*
        public IActionResult Index()
        {
            return View();
        }
        */
        public ViewResult Index()
        {
            return View();
        }

        public JsonResult GetProducts()
        {
            List<product> products = new List<product>()
            {
                new product(){Id=1, Name="p1"},
                new product(){Id=1, Name="P1"},
                new product(){Id=1, Name="P1"},
                new product(){Id=1, Name="P1"},

            };
            return Json(products);
        }
        public IActionResult GetProduct(int id)
        {
            if (id == 0)
                return NotFound();
            if (id == 1)
                return Ok(); ;
            List<product> products = new List<product>()
            {
                new product(){Id=1, Name="p1"},
                new product(){Id=1, Name="P1"},
                new product(){Id=1, Name="P1"},
                new product(){Id=1, Name="P1"},

            };
            return Json(products);
        }


        public RedirectToActionResult Redirect()
        {
            return RedirectToAction(nameof(GetProducts));
        }

        public ContentResult Content()
        {
            return Content(" <h1>Hello from content result</h1>", "text/html");
        }

        public RedirectResult RedirectFaceBook()
        {
            return Redirect("https://www.facebook.com");
        }
    }
}
