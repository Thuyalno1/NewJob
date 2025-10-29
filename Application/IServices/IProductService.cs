using Application.IRepository;
using Domain.Entities;

namespace Application.Services
{
	public interface IProductService
	{
		Task<Product?> GetProductAsync(int id);
		Task<List<Product>> GetAllProductsAsync();
		Task AddProductAsync(string name, decimal price);
	}
}
