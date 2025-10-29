using Application.DTOs.Common;
using Application.DTOs.ProductCategory;
using Application.IRepository;
using Core.Entities;
using Domain.Entities;

namespace Application.Services
{
	public interface IProductCategoryService
	{
		Task<ProductCategoryBaseDTO?> GetProductCategory(int id);
		Task<bool> Create(BaseRequestDTO<CreateProductCategoryDTO> model);
		Task<List<ProductCategoryItemDTO>> Search(BaseQueryDTO model);
		//Task<List<Product>> GetAllProductsAsync();
		//Task AddProductAsync(string name, decimal price);
	}
}
