using Application.DTOs.Article;
using Application.DTOs.Common;
using Application.IRepository;
using Core.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class ArticleRepository : IArticleRepository
    {
        private readonly AppDbContext _context;

        public ArticleRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ArticleBaseDTO> GetById(int id)
        {
            var result = await _context.Articles.Where(t => t.Id == id && t.TrangThai)
                .Select(t => new ArticleBaseDTO
                {
                    Id = t.Id,
                    Ma = t.Ma,
                    TrangThai = t.TrangThai,
                    TieuDe = t.TieuDe
                }).FirstOrDefaultAsync();

            return result;
        }

        public async Task<ArticleBaseDTO> GetByCode(string ma)
        {
            var result = await _context.Articles.Where(t => t.Ma == ma && t.TrangThai)
                .Select(t => new ArticleBaseDTO
                {
                    Id = t.Id,
                    Ma = t.Ma,
                    TrangThai = t.TrangThai,
                    TieuDe = t.TieuDe
                }).FirstOrDefaultAsync();

            return result;
        }

        public async Task Insert(Article article)
        {
            await _context.Articles.AddAsync(article);
            await _context.SaveChangesAsync();
        }

        public async Task Update(int id, string? tieuDe, string? noiDung) // cập nhật mềm các trường
        {
            var entity = await _context.Articles.FirstOrDefaultAsync(t => t.Id == id && t.TrangThai);
            if (entity == null) return;
            if (tieuDe != null) entity.TieuDe = tieuDe; // cập nhật tiêu đề nếu có
            if (noiDung != null) entity.NoiDung = noiDung; // cập nhật nội dung nếu có
            await _context.SaveChangesAsync();
        }

        public async Task<bool> SoftDelete(int id) // xóa mềm: TrangThai=false
        {
            var entity = await _context.Articles.FirstOrDefaultAsync(t => t.Id == id);
            if (entity == null) return false; // không tồn tại
            if (!entity.TrangThai) return true; // đã xóa mềm trước đó

            entity.TrangThai = false;

            // đồng thời xóa mềm các bản dịch liên quan (nếu còn active)
            var langs = await _context.ArticleLangueges
                .Where(x => x.ArticleId == id && x.TrangThai)
                .ToListAsync();
            foreach (var l in langs)
            {
                l.TrangThai = false;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Remove(int id) // xóa vật lý Article (cascade languages)
        {
            var entity = await _context.Articles.FirstOrDefaultAsync(t => t.Id == id);
            if (entity == null) return false;
            _context.Articles.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ArticleItemDTO>> Search(QueryDTO model)
        {
            var query = _context.Articles.Where(t => t.TrangThai).AsQueryable();

            if (!string.IsNullOrWhiteSpace(model.Keyword))
            {
                var kw = model.Keyword.ToLower().Trim();
                // hỗ trợ lọc theo Id nếu Keyword là số
                if (int.TryParse(kw, out var idFilter))
                {
                    query = query.Where(t => t.Id == idFilter);
                }
                else
                {
                    query = query.Where(t => (t.TieuDe ?? "").ToLower().Contains(kw) || t.Ma.ToLower().Contains(kw));
                }
            }

            model.Total = await query.CountAsync();

            // Hiển thị tất cả nếu IsGetAll = true; nếu không thì phân trang
            if (!model.IsGetAll)
            {
                query = query.OrderByDescending(t => t.Id)
                             .Skip(model.Skip)
                             .Take(model.PageSize);
            }
            else
            {
                query = query.OrderByDescending(t => t.Id);
            }

            var result = await query
                .Select(t => new ArticleItemDTO
                {
                    Id = t.Id,
                    Ma = t.Ma,
                    TieuDe = t.TieuDe,
                    TrangThai = t.TrangThai
                }).ToListAsync();

            return result;
        }
    }
}


