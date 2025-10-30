using System;
using System.Collections.Generic;

namespace Application.DTOs.Article
{
    public class CreateArticleDTO
    {
        public string Ma { get; set; }
        public string? TieuDe { get; set; }
        public string? NoiDung { get; set; }
    }

    public class CreateArticleLanguageDTO
    {
        public string Ma { get; set; }
        public string LanguageKey { get; set; }
        public string? TieuDe { get; set; }
        public string? NoiDung { get; set; }
        public int ArticleId { get; set; }
    }
}


