using Microsoft.AspNetCore.Mvc;
using WebApplicationProductos.Database;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApplicationProductos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SellersController : ControllerBase
    {
        private readonly AppDbContext _context;
        public SellersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/<SellersController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<SellersController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<SellersController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<SellersController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<SellersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
