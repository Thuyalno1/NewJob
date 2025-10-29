using Application.DTOs.Common;
using Application.DTOs.ProductCategory;
using Core.Entities;

namespace Application.IRepository
{
	public interface IProductCategoryRepository
	{
		Task<ProductCategoryBaseDTO> GetByCode(string ma);
		Task<ProductCategoryBaseDTO> GetById(int id);
		Task Insert(ProductCategory productCategory);
		Task<List<ProductCategoryItemDTO>> Search(BaseQueryDTO model);
		//Task<List<ProductCategoryDTO>> Search(SearchProductCategoryDTO model);
		//Task Add(AddProductCategoryDTO product);
	}
}
