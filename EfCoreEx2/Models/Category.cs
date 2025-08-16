using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfCoreEx2.Models
{
	[Table("CategoryTbl")]
	public class Category 
	{
		[Key]
		public Int64 CID { get; set; } 
		public string CategoryName { get; set; }

		[ForeignKey("MainCategory")]
		public Int64 MainCategoryID { get; set; }
		public virtual List<Product> Products { get; set; }
		public virtual MainCategory MainCategory { get; set; }
	}
}
