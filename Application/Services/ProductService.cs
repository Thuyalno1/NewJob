using Application.IRepository;
using Application.IServices.ExternalServices;
using Domain.Entities;
using Microsoft.Extensions.Logging;
using static Domain.Constants.MessageConstant;

namespace Application.Services
{
	public class ProductService : IProductService
	{
		private readonly ILogger<ProductService> _logger;
		private readonly IProductRepository _repository;
		private readonly IService1 _service1;

		public ProductService(ILogger<ProductService> logger, IProductRepository repository, IService1 service1)
		{
			_logger = logger;
			_repository = repository;
			_service1 = service1;
		}

		public async Task<Product?> GetProductAsync(int id)
		{
			_logger.LogError($"GetProductAsync id: {id}");

			var result = await _repository.GetByIdAsync(id);

			if (result == null) throw new KeyNotFoundException(CommonMessage.NOT_FOUND);

			return result;
		}

		public async Task<List<Product>> GetAllProductsAsync()
		{
			//return await _service1.GetAllProducts();

			return await _repository.GetAllAsync();
		}

		public async Task AddProductAsync(string name, decimal price)
		{
			var product = new Product
			{
				Name = name,
				Price = price,
				Status = Domain.Enums.ProductStatus.Active
			};
			await _repository.AddAsync(product);
		}

		public async Task AddProductAsync(string name, decimal price)
		{
			var product = new Product
			{
				Name = name,
				Price = price,
				Status = Domain.Enums.ProductStatus.Active
			};
			await _repository.AddAsync(product);
		}
	}
}
