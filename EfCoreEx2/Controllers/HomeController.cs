using EfCoreEx2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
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
		public IActionResult SearchByName(string PName)
		{
			if (PName == null)
			{
				return View("Index",this.cc.Products.ToList());
			}
			else
			{
				var res = this.cc.Products.Where(p=>p.ProductName.StartsWith(PName));
				return View("Index",res.ToList());
			}
		}

		[HttpGet]
		public IActionResult Create()
		{
			ViewBag.Categories = new SelectList(this.cc.Categories.ToList(),"CID","CategoryName");
			return View();
		}


		[HttpPost]
		public IActionResult Create(Product rec)
		{
			ViewBag.Categories = new SelectList(this.cc.Categories.ToList(), "CID", "CategoryName");

			if (ModelState.IsValid)
			{
				this.cc.Products.Add(rec); // it will add it only in collection
										   //reflect in database
				this.cc.SaveChanges();
				return RedirectToAction("Index");	
			}
			return View(rec);
		}


		[HttpGet]
		public IActionResult Edit(Int64 id)
		{
			//fetch record and display it in form. 
			var rec = this.cc.Products.Find(id);
			ViewBag.Categories = new SelectList(this.cc.Categories.ToList(), "CID", "CategoryName");
			return View(rec);
		}

		[HttpPost]
		public IActionResult Edit(Product rec)
		{
			if (ModelState.IsValid)
			{
				//var oldrec = this.cc.Products.Find(rec.ProductID);
				//oldrec.ProductName = rec.ProductName;
				//oldrec.MfgName = rec.MfgName;
				//oldrec.Price = rec.Price;
				//oldrec.ProdDesc = rec.ProdDesc;
				//oldrec.CategoryID = rec.CategoryID; //modify in collection
				//this.cc.SaveChanges();

				this.cc.Entry(rec).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
				this.cc.SaveChanges(); //update query

				return RedirectToAction("Index");
			}
			return View(rec);
		}

		[HttpGet]
		public IActionResult Delete(Int64 id)
		{
			//find record
			var rec = this.cc.Products.Find(id);
			//remove it from collection
			this.cc.Products.Remove(rec);
			this.cc.SaveChanges(); //delete qurey in database
			return RedirectToAction("Index");
		}
	}
}
