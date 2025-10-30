using Application.DTOs.Article;
using Application.DTOs.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IArticleService
    {
        Task<bool> Create(BaseRequestDTO<CreateArticleDTO> model);
        Task<ArticleBaseDTO> Get(int id);
        Task<List<ArticleItemDTO>> Search(QueryDTO model);
        Task<bool> Update(int id, BaseRequestDTO<UpdateArticleDTO> model); // cập nhật Article
        Task<bool> Delete(int id); // xóa mềm Article
    }

    public interface IArticleLanguageService
    {
        Task<bool> Create(BaseRequestDTO<CreateArticleLanguageDTO> model);
        Task<ArticleLanguageBaseDTO> Get(int id);
        Task<List<ArticleLanguageBaseDTO>> SearchByArticle(int articleId, QueryDTO model);
        Task<bool> Update(int id, BaseRequestDTO<UpdateArticleLanguageDTO> model); // cập nhật ArticleLanguage
        Task<bool> Delete(int id); // xóa mềm ArticleLanguage
    }
}


