using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ProductsController : BaseController
	{
		private readonly IProductService _service;

		public ProductsController(IProductService service)
		{
			_service = service;
		}

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var products = await _service.GetAllProductsAsync();
			return Ok(products);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> Get(int id)
		{
			var product = await _service.GetProductAsync(id);
			return Ok(product);
		}

		[HttpPost]
		public async Task<IActionResult> Create([FromBody] string name, [FromQuery] decimal price)
		{
			await _service.AddProductAsync(name, price);
			return Ok();
		}
	}
}
