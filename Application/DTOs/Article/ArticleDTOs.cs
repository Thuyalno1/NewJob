namespace Application.DTOs.Article
{
    public class ArticleBaseDTO
    {
        public int Id { get; set; }
        public string Ma { get; set; }
        public bool TrangThai { get; set; }
        public string? TieuDe { get; set; }
    }

    public class ArticleItemDTO
    {
        public int Id { get; set; }
        public string Ma { get; set; }
        public string? TieuDe { get; set; }
        public bool TrangThai { get; set; }
    }

    public class ArticleLanguageBaseDTO
    {
        public int Id { get; set; }
        public string Ma { get; set; }
        public string LanguageKey { get; set; }
        public string? TieuDe { get; set; }
        public bool TrangThai { get; set; }
        public int ArticleId { get; set; }
    }
}


