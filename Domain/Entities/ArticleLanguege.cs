using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class ArticleLanguege
    {
        public int Id { get; set; }                // Khóa chính
        public string Ma { get; set; }             // Mã ngôn ngữ bài viết
        public bool TrangThai { get; set; }        // Trạng thái hoạt động

        public string LanguageKey { get; set; }    // Mã ngôn ngữ (vd: "vi", "en")
        public string? TieuDe { get; set; }        // Tiêu đề theo ngôn ngữ
        public string? NoiDung { get; set; }       // Nội dung theo ngôn ngữ

        public int ArticleId { get; set; }         // Khóa ngoại tới Article
        public Article? Article { get; set; }      // Navigation property
    }
}
