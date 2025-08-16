using EfCoreEx2.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace EfCoreEx2.Controllers
{
	public class HomeController : Controller
	{
		CompanyContext cc;
		public HomeController(CompanyContext cc)
		{
			this.cc = cc;
		}
		public IActionResult Index()
		{
			var res = this.cc.Products.ToList();
			return View(res);
		}
	}
}
