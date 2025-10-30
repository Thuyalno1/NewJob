using Application.DTOs.Article;
using Application.DTOs.Common;
using Application.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArticlesController : BaseController
    {
        private readonly IArticleService _service;

        public ArticlesController(IArticleService service)
        {
            _service = service;
        }

        [HttpGet("{id}")] 
        public async Task<BaseResponseDTO<ArticleBaseDTO>> Get(int id)
        {
            return await HandleException(_service.Get(id)); // gọi Service lấy chi tiết Article
        }

        [HttpPost]
        public async Task<BaseResponseDTO<bool>> Create(CreateArticleDTO request)
        {
            var model = new BaseRequestDTO<CreateArticleDTO>
            {
                ActionBy = UserId,
                LanguageKey = Language,
                IsAdmin = IsAdmin,
                Request = request
            };
            return await HandleException(_service.Create(model)); // gọi Service tạo Article
        }

        [HttpGet("search")]
        public async Task<BaseResponseDTO<List<ArticleItemDTO>>> Search([FromQuery] BaseQueryDTO request)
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

            var result = await HandleException(_service.Search(model)); // gọi Service tìm kiếm + phân trang
            result.MetaData = new MetaDataDTO
            {
                Page = model.Page,
                PageSize = model.PageSize,
                Total = model.Total
            };
            return result;
        }

        [HttpPut("{id}")]
        public async Task<BaseResponseDTO<bool>> Update(int id, UpdateArticleDTO request)
        {
            var model = new BaseRequestDTO<UpdateArticleDTO>
            {
                ActionBy = UserId,
                LanguageKey = Language,
                IsAdmin = IsAdmin,
                Request = request
            };
            return await HandleException(_service.Update(id, model)); // cập nhật Article
        }

        [HttpDelete("{id}")]
        public async Task<BaseResponseDTO<bool>> Delete(int id)
        {
            return await HandleException(_service.Delete(id)); // xóa mềm Article
        }
    }
}


