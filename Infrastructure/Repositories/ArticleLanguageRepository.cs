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
    public class ArticleLanguageRepository : IArticleLanguageRepository
    {
        private readonly AppDbContext _context;

        public ArticleLanguageRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ArticleLanguageBaseDTO> GetById(int id)
        {
            var result = await _context.ArticleLangueges.Where(t => t.Id == id && t.TrangThai)
                .Select(t => new ArticleLanguageBaseDTO
                {
                    Id = t.Id,
                    Ma = t.Ma,
                    LanguageKey = t.LanguageKey,
                    TieuDe = t.TieuDe,
                    TrangThai = t.TrangThai,
                    ArticleId = t.ArticleId
                }).FirstOrDefaultAsync();

            return result;
        }

        public async Task<ArticleLanguageBaseDTO> GetByCode(string ma, string languageKey)
        {
            var result = await _context.ArticleLangueges.Where(t => t.Ma == ma && t.LanguageKey == languageKey && t.TrangThai)
                .Select(t => new ArticleLanguageBaseDTO
                {
                    Id = t.Id,
                    Ma = t.Ma,
                    LanguageKey = t.LanguageKey,
                    TieuDe = t.TieuDe,
                    TrangThai = t.TrangThai,
                    ArticleId = t.ArticleId
                }).FirstOrDefaultAsync();

            return result;
        }

        public async Task Insert(ArticleLanguege articleLanguage)
        {
            await _context.ArticleLangueges.AddAsync(articleLanguage);
            await _context.SaveChangesAsync();
        }

        public async Task Update(int id, string? tieuDe, string? noiDung) // cập nhật mềm các trường
        {
            var entity = await _context.ArticleLangueges.FirstOrDefaultAsync(t => t.Id == id && t.TrangThai);
            if (entity == null) return;
            if (tieuDe != null) entity.TieuDe = tieuDe; // cập nhật tiêu đề nếu có
            if (noiDung != null) entity.NoiDung = noiDung; // cập nhật nội dung nếu có
            await _context.SaveChangesAsync();
        }

        public async Task<bool> SoftDelete(int id) // xóa mềm: TrangThai=false
        {
            var entity = await _context.ArticleLangueges.FirstOrDefaultAsync(t => t.Id == id);
            if (entity == null) return false; // không tồn tại
            if (!entity.TrangThai) return true; // đã xóa mềm trước đó

            entity.TrangThai = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Remove(int id) // xóa vật lý 1 bản dịch
        {
            var entity = await _context.ArticleLangueges.FirstOrDefaultAsync(t => t.Id == id);
            if (entity == null) return false;
            _context.ArticleLangueges.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ArticleLanguageBaseDTO>> SearchByArticle(int articleId, QueryDTO model)
        {
            var query = _context.ArticleLangueges.Where(t => t.TrangThai && t.ArticleId == articleId).AsQueryable();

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
                .Select(t => new ArticleLanguageBaseDTO
                {
                    Id = t.Id,
                    Ma = t.Ma,
                    LanguageKey = t.LanguageKey,
                    TieuDe = t.TieuDe,
                    TrangThai = t.TrangThai,
                    ArticleId = t.ArticleId
                }).ToListAsync();

            return result;
        }
    }
}


