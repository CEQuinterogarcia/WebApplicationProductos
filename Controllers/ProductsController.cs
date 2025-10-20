using Bogus;
using Microsoft.AspNetCore.Mvc;
using WebApplicationProductos.Database;
using WebApplicationProductos.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApplicationProductos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ProductsController(AppDbContext context)
        {
            _context = context;
        }
        // GET: api/<ProductsController>
        [HttpGet]
       /* public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }*/
       public async Task<ActionResult> Get() { 
           var products = _context.Products.ToList();
            if (products == null || products.Count == 0)
            {
                return NotFound("No products found.");
            }
            return Ok(products);
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ProductsController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<ProductsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ProductsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }

        [HttpPost("seed")]
        public async Task<IActionResult> SeedProducts()
        {
            var faker = new Faker<Product>()
                .RuleFor(p => p.Id, f => Guid.NewGuid())
                .RuleFor(p => p.Name, f => f.Commerce.ProductName())
                .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
                .RuleFor(p => p.Price, f => decimal.Parse(f.Commerce.Price(10, 500)))
                .RuleFor(p => p.Stock, f => f.Random.Int(0, 100))
                .RuleFor(p => p.SellerId, f => Guid.NewGuid()); // Puedes usar IDs reales si ya tienes vendedores

            var products = faker.Generate(100);

            await _context.Products.AddRangeAsync(products);
            await _context.SaveChangesAsync();

            return Ok($"{products.Count} products inserted successfully.");
        }

    }
}
