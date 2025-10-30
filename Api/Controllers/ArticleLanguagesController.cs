using Application.DTOs.Article;
using Application.DTOs.Common;
using Application.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/articles/{articleId:int}/languages")]
    public class ArticleLanguagesController : BaseController
    {
        private readonly IArticleLanguageService _service;

        public ArticleLanguagesController(IArticleLanguageService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<BaseResponseDTO<ArticleLanguageBaseDTO>> Get(int articleId, int id)
        {
            return await HandleException(_service.Get(id)); // lấy chi tiết bản dịch theo id
        }

        [HttpPost]
        public async Task<BaseResponseDTO<bool>> Create(int articleId, CreateArticleLanguageDTO request)
        {
            request.ArticleId = articleId;
            var model = new BaseRequestDTO<CreateArticleLanguageDTO>
            {
                ActionBy = UserId,
                LanguageKey = Language,
                IsAdmin = IsAdmin,
                Request = request
            };
            return await HandleException(_service.Create(model)); // tạo bản dịch mới
        }

        [HttpGet("search")]
        public async Task<BaseResponseDTO<List<ArticleLanguageBaseDTO>>> Search(int articleId, [FromQuery] BaseQueryDTO request)
        {
            var model = new QueryDTO
            {
                ActionBy = UserId,
                LanguageKey = Language,
                IsAdmin = IsAdmin,
                Page = request.Page,
                PageSize = request.PageSize,
                Keyword = request.Keyword
            };
            // Nếu PageSize <= 0 thì hiển thị tất cả
            if (request.PageSize <= 0) model.IsGetAll = true;

            var result = await HandleException(_service.SearchByArticle(articleId, model)); // tìm kiếm theo ArticleId
            result.MetaData = new MetaDataDTO
            {
                Page = model.Page,
                PageSize = model.PageSize,
                Total = model.Total
            };
            return result;
        }

        [HttpPut("{id}")]
        public async Task<BaseResponseDTO<bool>> Update(int articleId, int id, UpdateArticleLanguageDTO request)
        {
            var model = new BaseRequestDTO<UpdateArticleLanguageDTO>
            {
                ActionBy = UserId,
                LanguageKey = Language,
                IsAdmin = IsAdmin,
                Request = request
            };
            return await HandleException(_service.Update(id, model)); // cập nhật bản dịch
        }

        [HttpDelete("{id}")]
        public async Task<BaseResponseDTO<bool>> Delete(int articleId, int id)
        {
            return await HandleException(_service.Delete(id)); // xóa mềm bản dịch
        }
    }
}


