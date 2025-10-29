using Application.DTOs.Common;
using Application.DTOs.ProductCategory;
using Application.IRepository;
using Application.IServices.ExternalServices;
using Core.Entities;
using Domain.Entities;
using Microsoft.Extensions.Logging;
using static Domain.Constants.MessageConstant;

namespace Application.Services
{
	public class ProductCategoryService : IProductCategoryService
	{
		private readonly ILogger<ProductCategoryService> _logger;
		private readonly IProductCategoryRepository _repository;

		public ProductCategoryService(ILogger<ProductCategoryService> logger, IProductCategoryRepository repository)
		{
			_logger = logger;
			_repository = repository;
		}

		public async Task<bool> Create(BaseRequestDTO<CreateProductCategoryDTO> model)
		{
			// validate 
			if (string.IsNullOrWhiteSpace(model.Request.Ma) || string.IsNullOrWhiteSpace(model.Request.Mota))
			{
				throw new ApplicationException(ProductCategroyMessage.MISSING_PARAM_MA_MOTA);
			}

			var exists = await _repository.GetByCode(model.Request.Ma);
			if (exists != null)
			{
				throw new ApplicationException(ProductCategroyMessage.MA_USED);
			}

			// insert
			await _repository.Insert(new ProductCategory()
			{
				Ma = model.Request.Ma,
				Mota = model.Request.Mota,
				Ten = model.Request.Ten,
				TrangThai = true
			});

			return true;
		}

		public async Task<ProductCategoryBaseDTO> GetProductCategory(int id)
		{
			// validate
			if (id <= 0)
			{
				throw new ApplicationException(ProductCategroyMessage.NOT_FOUND_PRODUCT_CATEGORY);
			}

			// lấy dữ liệu
			var result = await _repository.GetById(id);

			if (result == null)
			{
				throw new ApplicationException(ProductCategroyMessage.NOT_FOUND_PRODUCT_CATEGORY);
			}

			//trả về
			return result;
		}

		public async Task<List<ProductCategoryItemDTO>> Search(BaseQueryDTO model)
		{
			// validate
			//if (id <= 0)
			//{
			//	throw new ApplicationException(ProductCategroyMessage.NOT_FOUND_PRODUCT_CATEGORY);
			//}

			// lấy dữ liệu
			var result = await _repository.Search(model);

			//if (result == null)
			//{
			//	throw new ApplicationException(ProductCategroyMessage.NOT_FOUND_PRODUCT_CATEGORY);
			//}

			//trả về
			return result;
		}
	}
}
