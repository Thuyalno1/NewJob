namespace Application.DTOs.Article
{
    public class UpdateArticleDTO // DTO cho cập nhật Article
    {
        public string? TieuDe { get; set; } // Tiêu đề mới
        public string? NoiDung { get; set; } // Nội dung mới
    }

    public class UpdateArticleLanguageDTO // DTO cho cập nhật ArticleLanguage
    {
        public string? TieuDe { get; set; } // Tiêu đề theo ngôn ngữ mới
        public string? NoiDung { get; set; } // Nội dung theo ngôn ngữ mới
    }
}


