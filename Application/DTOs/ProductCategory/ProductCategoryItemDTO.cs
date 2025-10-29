using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.ProductCategory
{
	public class ProductCategoryItemDTO
	{
		public int Id { get; set; }
		public string Ma { get; set; }
		public string Ten { get; set; }
		public string Mota { get; set; }
		public bool TrangThai { get; set; }
	}
}
