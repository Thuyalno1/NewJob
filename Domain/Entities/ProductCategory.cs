using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
	public class ProductCategory : BaseCode
	{
		public string Ten { get; set; }
		public string Mota { get; set; }
		//public ICollection<ProductCategoryLaguage> Language { get; set; }
	}
}
