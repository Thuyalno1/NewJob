
using Application.DTOs.Article;
using Application.DTOs.Common;
using Application.IRepository;
using Core.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Domain.Constants.MessageConstant;

namespace Application.Services
{
    public class ArticleService : IArticleService
    {
        private readonly ILogger<ArticleService> _logger;
        private readonly IArticleRepository _repository;

        public ArticleService(ILogger<ArticleService> logger, IArticleRepository repository)
        {
            _logger = logger;
            _repository = repository;
        }

        public async Task<bool> Create(BaseRequestDTO<CreateArticleDTO> model)
        {
            if (model?.Request == null || string.IsNullOrWhiteSpace(model.Request.Ma))
            {
                throw new ApplicationException("MISSING_PARAM_MA");
            }

            var exists = await _repository.GetByCode(model.Request.Ma);
            if (exists != null)
            {
                throw new ApplicationException("MA_USED");
            }

            await _repository.Insert(new Article
            {
                Ma = model.Request.Ma,
                TieuDe = model.Request.TieuDe,
                NoiDung = model.Request.NoiDung,
                TrangThai = true
            });

            return true;
        }

        public async Task<ArticleBaseDTO> Get(int id)
        {
            if (id <= 0)
            {
                throw new ApplicationException("NOT_FOUND_ARTICLE");
            }

            var result = await _repository.GetById(id);
            if (result == null)
            {
                throw new ApplicationException("NOT_FOUND_ARTICLE");
            }
            return result;
        }

        public Task<List<ArticleItemDTO>> Search(QueryDTO model)
        {
            return _repository.Search(model);
        }

        public async Task<bool> Update(int id, BaseRequestDTO<UpdateArticleDTO> model) // cập nhật Article
        {
            if (id <= 0 || model?.Request == null)
            {
                throw new ApplicationException("INVALID_INPUT");
            }
            await _repository.Update(id, model.Request.TieuDe, model.Request.NoiDung);
            return true;
        }

        public async Task<bool> Delete(int id) // xóa vật lý Article
        {
            if (id <= 0)
            {
                throw new ApplicationException("INVALID_INPUT");
            }
            var ok = await _repository.Remove(id);
            if (!ok) throw new ApplicationException("NOT_FOUND_ARTICLE");
            return ok;
        }
    }

    public class ArticleLanguageService : IArticleLanguageService
    {
        private readonly ILogger<ArticleLanguageService> _logger;
        private readonly IArticleLanguageRepository _repository;

        public ArticleLanguageService(ILogger<ArticleLanguageService> logger, IArticleLanguageRepository repository)
        {
            _logger = logger;
            _repository = repository;
        }

        public async Task<bool> Create(BaseRequestDTO<CreateArticleLanguageDTO> model)
        {
            if (model?.Request == null || string.IsNullOrWhiteSpace(model.Request.Ma) || string.IsNullOrWhiteSpace(model.Request.LanguageKey))
            {
                throw new ApplicationException("MISSING_PARAM_MA_LANGUAGE");
            }

            var exists = await _repository.GetByCode(model.Request.Ma, model.Request.LanguageKey);
            if (exists != null)
            {
                throw new ApplicationException("MA_LANGUAGE_USED");
            }

            await _repository.Insert(new ArticleLanguege
            {
                Ma = model.Request.Ma,
                LanguageKey = model.Request.LanguageKey,
                TieuDe = model.Request.TieuDe,
                NoiDung = model.Request.NoiDung,
                ArticleId = model.Request.ArticleId,
                TrangThai = true
            });
            return true;
        }

        public async Task<ArticleLanguageBaseDTO> Get(int id)
        {
            if (id <= 0)
            {
                throw new ApplicationException("NOT_FOUND_ARTICLE_LANGUAGE");
            }
            var result = await _repository.GetById(id);
            if (result == null)
            {
                throw new ApplicationException("NOT_FOUND_ARTICLE_LANGUAGE");
            }
            return result;
        }

        public Task<List<ArticleLanguageBaseDTO>> SearchByArticle(int articleId, QueryDTO model)
        {
            if (articleId <= 0)
            {
                throw new ApplicationException("NOT_FOUND_ARTICLE");
            }
            return _repository.SearchByArticle(articleId, model);
        }

        public async Task<bool> Update(int id, BaseRequestDTO<UpdateArticleLanguageDTO> model) // cập nhật ArticleLanguage
        {
            if (id <= 0 || model?.Request == null)
            {
                throw new ApplicationException("INVALID_INPUT");
            }
            await _repository.Update(id, model.Request.TieuDe, model.Request.NoiDung);
            return true;
        }

        public async Task<bool> Delete(int id) // xóa vật lý ArticleLanguage
        {
            if (id <= 0)
            {
                throw new ApplicationException("INVALID_INPUT");
            }
            var ok = await _repository.Remove(id);
            if (!ok) throw new ApplicationException("NOT_FOUND_ARTICLE_LANGUAGE");
            return ok;
        }
    }
}


