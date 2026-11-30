using System.Text;
using MVC01.Models;
using Microsoft.AspNetCore.Mvc;

namespace MVC01.Controllers
{
    [Route("results")]
    public class ResultsController : Controller
    {
        private readonly ProductStore _store;

        public ResultsController(ProductStore store)
        {
            _store = store;
        }

        // GET /results/view
        [HttpGet("view")]
        public IActionResult ShowView()
        {
            return View(_store.GetAll());
        }

        // GET /results/partial
        [HttpGet("partial")]
        public IActionResult ShowPartial()
        {
            return PartialView("_Info", "This is a partial view, it has no layout.");
        }

        // GET /results/content
        [HttpGet("content")]
        public ContentResult PlainText()
        {
            return Content("Just plain text");
        }

        // GET /results/json
        [HttpGet("json")]
        public JsonResult JsonData()
        {
            return Json(new { Id = 1, Name = "Laptop" });
        }

        // GET /results/redirect-action
        [HttpGet("redirect-action")]
        public IActionResult GoToProducts()
        {
            return RedirectToAction("Index", "Products");
        }

        // GET /results/redirect-url
        [HttpGet("redirect-url")]
        public IActionResult GoToUrl()
        {
            return Redirect("https://learn.microsoft.com/aspnet/core");
        }

        // GET /results/status/418
        [HttpGet("status/{code:range(100,599)}")]
        public IActionResult Status(int code)
        {
            return StatusCode(code);
        }

        // GET /results/product/2  (200, 400 or 404 depending on the id)
        [HttpGet("product/{id:int:min(1)}")]
        public IActionResult GetProduct(int id)
        {
            if (id > 100)
                return BadRequest("id must be 100 or less");

            var product = _store.GetById(id);
            if (product is null)
                return NotFound();

            return Ok(product);
        }

        // GET /results/file
        [HttpGet("file")]
        public IActionResult DownloadFile()
        {
            var lines = _store.GetAll().Select(p => $"{p.Id},{p.Name},{p.Price}");
            var bytes = Encoding.UTF8.GetBytes(string.Join(Environment.NewLine, lines));

            return File(bytes, "text/plain", "products.txt");
        }
    }
}
