using Microsoft.EntityFrameworkCore;

namespace EfCoreEx2.Models
{
	public class CompanyContext:DbContext
	{
		public CompanyContext(DbContextOptions<CompanyContext> opt):base(opt){}
		
		public DbSet<Category> Categories { get; set; }
		public DbSet<Product> Products { get; set; }
		public DbSet<MainCategory>	MainCategories  { get; set; }
	}
}
