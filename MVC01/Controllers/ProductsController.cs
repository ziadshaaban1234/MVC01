using MVC01.Models;
using Microsoft.AspNetCore.Mvc;

namespace MVC01.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ProductStore _store;

        public ProductsController(ProductStore store)
        {
            _store = store;
        }

        // GET /Products
        public IActionResult Index()
        {
            return View(_store.GetAll());
        }

        // GET /Products/Details/2  or  /shop/2
        public IActionResult Details(int id)
        {
            var product = _store.GetById(id);
            if (product is null)
                return NotFound();

            return View(product);
        }

        // GET /Products/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST /Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (!ModelState.IsValid)
                return View(product);

            _store.Add(product);
            return RedirectToAction("Index");
        }

        // GET /products/getpros
        [HttpGet("products/getpros")]
        public IActionResult GetProducts()
        {
            return Json(_store.GetAll());
        }

        [NonAction]
        public string Helper()
        {
            return "this method is public but can't be reached by a URL";
        }
    }
}
