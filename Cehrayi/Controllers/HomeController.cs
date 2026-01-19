using System.Diagnostics;

using Microsoft.AspNetCore.Mvc;

namespace Cehrayi.Controllers
{
    public class HomeController : Controller
    {
       

        public IActionResult Index()
        {
            return View();
        }

        

    }
}
