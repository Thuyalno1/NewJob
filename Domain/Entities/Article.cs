using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Article
    {
        public int Id { get; set; }               // Khóa chính
        public string Ma { get; set; }            // Mã bài viết
        public bool TrangThai { get; set; }       // Trạng thái hoạt động

        public string? TieuDe { get; set; }       // Tiêu đề bài viết
        public string? NoiDung { get; set; }      // Nội dung bài viết
        public DateTime NgayTao { get; set; } = DateTime.UtcNow;  // Ngày tạo

        // Quan hệ 1-nhiều với ArticleLanguage
        public ICollection<ArticleLanguege>? ArticleLangueges { get; set; }


    }
}
