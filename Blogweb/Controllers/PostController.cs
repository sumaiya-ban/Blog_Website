using Microsoft.AspNetCore.Mvc;

namespace Blogweb.Controllers
{
    public class PostController : Controller
    {
        public IActionResult Create()
        {
            return View();
        }
    }
}
