using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfCoreEx2.Models
{
	[Table("ProductTbl")]
	public class Product
	{
		[Key]
		public Int64 ProductID { get; set; }
		[Required(ErrorMessage ="Product Name Required")]
		public string ProductName { get; set; }
		[Required(ErrorMessage ="MfgName Required")]
		public string MfgName { get; set; }
		[Required(ErrorMessage ="Product Descripton Required")]
		public string ProdDesc { get; set; }

		[Required(ErrorMessage ="Price Required")]
		[Range(1000,10000,ErrorMessage ="Minimum 1000 and Maximum 10000")]
		public decimal Price { get; set; }
		
		[ForeignKey("Category")]
		public Int64 CategoryID { get; set; }
		public virtual Category Category { get; set; } 
	}
}
