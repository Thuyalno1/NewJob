using Application.DTOs.Common;
using Application.DTOs.ProductCategory;
using Application.IRepository;
using Core.Entities;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Net.WebSockets;

namespace Infrastructure.Repositories
{
	public class ProductCategoryRepository : IProductCategoryRepository
	{
		private readonly AppDbContext _context;

		public ProductCategoryRepository(AppDbContext context)
		{
			_context = context;
		}

		public async Task<ProductCategoryBaseDTO> GetByCode(string ma)
		{
			var result = await _context.ProductCategories.Where(t => t.Ma == ma && t.TrangThai)
									   .Select(t => new ProductCategoryBaseDTO()
									   {
										   Ma = t.Ma,
										   Ten = t.Ten
									   }).FirstOrDefaultAsync();

			return result;
		}

		public async Task<ProductCategoryBaseDTO> GetById(int id)
		{
			var result = await _context.ProductCategories.Where(t => t.Id == id && t.TrangThai)
									   .Select(t => new ProductCategoryBaseDTO()
									   {
										   Ma = t.Ma,
										   Ten = t.Ten
									   }).FirstOrDefaultAsync();

			return result;
		}

		public async Task Insert(ProductCategory productCategory)
		{
			await _context.ProductCategories.AddAsync(productCategory);
			await _context.SaveChangesAsync();
		}

		public async Task<List<ProductCategoryItemDTO>> Search(BaseQueryDTO model)
		{
			var query = _context.ProductCategories.Where(t => t.TrangThai).AsQueryable();

			if (!string.IsNullOrWhiteSpace(model.Keyword))
			{
				model.Keyword = model.Keyword.ToLower().Trim();

				query = query.Where(t => t.Ten.ToLower().Contains(model.Keyword));
			}

			model.Total = await query.CountAsync();

			var result = await query.Skip(model.Skip).Take(model.PageSize)
									.Select(t => new ProductCategoryItemDTO()
									{
										Id = t.Id,
										Ma = t.Ma,
										Mota = t.Mota,
										Ten = t.Ten,
										TrangThai = t.TrangThai
									}).ToListAsync();

			return result;
		}
	}
}
