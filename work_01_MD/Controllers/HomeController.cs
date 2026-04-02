using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using work_01_MD.Models;

namespace work_01_MD.Controllers
{
    public class HomeController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public async Task<ActionResult> Index()

        {
            ViewBag.BagCount = db.Bags.Count();
            ViewBag.BrandCount = db.Brands.Count();
            ViewBag.CategoryCount = db.Categories.Count();

            var Bags = db.Bags.Include(j => j.Stocks).Include(j => j.Category).Include(j => j.Brand).OrderByDescending(b => b.BagId);
            return View(await Bags.ToListAsync());
        }


    }
}