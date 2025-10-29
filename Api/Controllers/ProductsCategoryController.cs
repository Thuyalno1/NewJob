using Application.DTOs.Common;
using Application.DTOs.ProductCategory;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ProductsCategoryController : BaseController
	{
		private readonly IProductCategoryService _service;

		public ProductsCategoryController(IProductCategoryService service)
		{
			_service = service;
		}

		//[HttpGet]
		//public async Task<IActionResult> GetAll()
		//{
		//	var products = await _service.GetProductCategory();
		//	return Ok(products);
		//}

		[HttpGet("{id}")]
		public async Task<BaseResponseDTO<ProductCategoryBaseDTO>> Get(int id)
		{
			var product = await HandleException(_service.GetProductCategory(id));

			return product;
		}

		[HttpPost]
		public async Task<BaseResponseDTO<bool>> Create(CreateProductCategoryDTO request)
		{
			var model = new BaseRequestDTO<CreateProductCategoryDTO>()
			{
				ActionBy = UserId,
				LanguageKey = Language,
				IsAdmin = IsAdmin,
				Request = request,
			};

			return await HandleException(_service.Create(model));
		}

		[HttpGet("search")]
		public async Task<BaseResponseDTO<List<ProductCategoryItemDTO>>> Search([FromQuery] BaseQueryDTO request)
		{
			var model = new QueryDTO()
			{
				ActionBy = UserId,
				LanguageKey = Language,
				IsAdmin = IsAdmin,
				Page = request.Page,
				PageSize = request.PageSize,
				Keyword = request.Keyword,
			};

			var result = await HandleException(_service.Search(model));

			result.MetaData = new MetaDataDTO()
			{
				Page = model.Page,
				PageSize = model.PageSize,
				Total = model.Total
			};

			return result;
		}
	}
}
