using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
	public class ProductCategoryLaguage
	{
		public string LanguageKey { get; set; }
		public string Ten { get; set; }
		public string Mota { get; set; }
		public int ProductCategoryId { get; set; }
		public ProductCategory ProductCategory { get; set; }
	}
}
