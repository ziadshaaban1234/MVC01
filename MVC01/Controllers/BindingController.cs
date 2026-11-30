using MVC01.Models;
using Microsoft.AspNetCore.Mvc;

namespace MVC01.Controllers
{
    [Route("binding")]
    public class BindingController : Controller
    {
        // GET /binding/route/5
        [HttpGet("route/{id:int}")]
        public IActionResult FromRouteDemo([FromRoute] int id)
        {
            return Content($"id from the route = {id}");
        }

        // GET /binding/query?name=Ali&age=20
        [HttpGet("query")]
        public IActionResult FromQueryDemo([FromQuery] string? name, [FromQuery] int age)
        {
            return Content($"name = {name}, age = {age}");
        }

        // GET /binding/details/5?sort=name  (id from the route, sort from the query string)
        [HttpGet("details/{id:int}")]
        public IActionResult Details(int id, string? sort)
        {
            return Json(new { id, sort });
        }

        // GET /binding/header
        [HttpGet("header")]
        public IActionResult FromHeaderDemo([FromHeader(Name = "User-Agent")] string? userAgent)
        {
            return Content($"User-Agent = {userAgent}");
        }

        // GET /binding/numbers?ids=1&ids=2&ids=3
        [HttpGet("numbers")]
        public IActionResult Numbers(List<int> ids)
        {
            return Content($"count = {ids.Count}, sum = {ids.Sum()}");
        }

        // GET /binding/age?age=abc  -> age stays 0 and ModelState has an error
        [HttpGet("age")]
        public IActionResult Age(int age)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return Json(new { age, isValid = ModelState.IsValid, errors });
        }

        // POST /binding/body  with a JSON body like {"name":"Mouse","price":50}
        [HttpPost("body")]
        public IActionResult FromBodyDemo([FromBody] Product? product)
        {
            if (product is null || !ModelState.IsValid)
                return BadRequest(ModelState);

            return Json(product);
        }

        // GET /binding/services
        [HttpGet("services")]
        public IActionResult FromServicesDemo([FromServices] ProductStore store)
        {
            return Content($"{store.GetAll().Count} products in the store");
        }
    }
}
