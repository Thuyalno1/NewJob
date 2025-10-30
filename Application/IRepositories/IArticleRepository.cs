using Application.DTOs.Article;
using Application.DTOs.Common;
using Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.IRepository
{
    public interface IArticleRepository
    {
        Task<ArticleBaseDTO> GetById(int id); // Lấy bản dịch bài viết theo id.
        Task<ArticleBaseDTO> GetByCode(string ma);
        Task Insert(Article article);
        Task Update(int id, string? tieuDe, string? noiDung); // cập nhật tiêu đề/nội dung
        Task<bool> SoftDelete(int id); // đặt TrangThai=false
        Task<bool> Remove(int id); // xóa vật lý
        Task<List<ArticleItemDTO>> Search(QueryDTO model);
    }

    public interface IArticleLanguageRepository
    {
        Task<ArticleLanguageBaseDTO> GetById(int id); //Lấy bản dịch theo mã bài viết (ma) và mã ngôn ngữ (languageKey
        Task<ArticleLanguageBaseDTO> GetByCode(string ma, string languageKey);
        Task Insert(ArticleLanguege articleLanguage);
        Task Update(int id, string? tieuDe, string? noiDung); // cập nhật tiêu đề/nội dung
        Task<bool> SoftDelete(int id); // đặt TrangThai=false
        Task<bool> Remove(int id); // xóa vật lý
        Task<List<ArticleLanguageBaseDTO>> SearchByArticle(int articleId, QueryDTO model);
    }
}


