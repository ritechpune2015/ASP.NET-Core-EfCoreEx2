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
		public string ProductName { get; set; }
		public string MfgName { get; set; }
		public string ProdDesc { get; set; }
		public decimal Price { get; set; }
		//public Int64 CID { get; set; } //by convention
		[ForeignKey("Category")]
		public Int64 CategoryID { get; set; }
		public virtual Category Category { get; set; } 
	}
}
