using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using work_01_MD.Models;
using work_01_MD.Models.ViewModels;

namespace work_01_MD.Controllers
{
    [Authorize(Roles ="Admin")]
    public class BagsController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        // GET: Bags

        public async Task<ActionResult> Index()
        {
            var Bags = db.Bags.Include(j => j.Stocks).Include(j => j.Category).Include(j => j.Brand).OrderByDescending(b => b.BagId);
            return View(await Bags.ToListAsync());
        }

        // GET: Bags/Create (Used for the Modal)
        //[Authorize(Roles = "Admin")] 
        public ActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(db.Categories, "CategoryId", "CategoryName");
            ViewBag.BrandId = new SelectList(db.Brands, "BrandId", "BrandName");

            var model = new BagInputModel();
            model.Stocks.Add(new Stock());

            // RETURN PARTIAL VIEW (Important for Modal)
            return PartialView("_CreateForm", model);
        }

        // POST: Bags/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult> Create(BagInputModel model)
        {
            if (ModelState.IsValid)
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // 1. Handle Image
                        string fileName = "default.png";
                        if (model.Picture != null)
                        {
                            string extension = Path.GetExtension(model.Picture.FileName);
                            fileName = Guid.NewGuid().ToString() + extension;
                            string path = Path.Combine(Server.MapPath("~/Images"), fileName);
                            model.Picture.SaveAs(path);
                        }

                        // 2. Master Record (Bag)
                        var bag = new Bag
                        {
                            Name = model.Name,
                            ManufactureDate = model.ManufactureDate,
                            OnSale = model.OnSale,
                            BrandId = model.BrandId,
                            CategoryId = model.CategoryId,
                            Picture = fileName
                        };
                        db.Bags.Add(bag);
                        await db.SaveChangesAsync();

                        // 3. Detail Records (Stocks via Stored Procedure)
                        if (model.Stocks != null && model.Stocks.Any())
                        {
                            foreach (var stock in model.Stocks)
                            {
                                await db.Database.ExecuteSqlCommandAsync(
                                    @"EXEC spInsertStock @color, @price, @quantity, @bagId",
                                    new SqlParameter("@color", (int)stock.Color),
                                    new SqlParameter("@price", stock.Price),
                                    new SqlParameter("@quantity", stock.Quantity),
                                    new SqlParameter("@bagId", bag.BagId)
                                );
                            }
                        }

                        transaction.Commit();

                        // RETURN JSON SUCCESS
                        return Json(new { success = true, message = "Bag Saved Successfully!" });
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return Json(new { success = false, message = ex.Message });
                    }
                }
            }

            // Validation Failed
            return Json(new { success = false, message = "Please check your inputs." });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var bag = await db.Bags.Include(b => b.Stocks).FirstOrDefaultAsync(b => b.BagId == id);
            if (bag == null) return HttpNotFound();

            
            ViewBag.CategoryId = new SelectList(db.Categories, "CategoryId", "CategoryName",bag.CategoryId);
            ViewBag.BrandId = new SelectList(db.Brands, "BrandId", "BrandName",bag.BrandId);

            var model = new BagEditModel
            {
                BagId = bag.BagId,
                Name = bag.Name,
                ManufactureDate = bag.ManufactureDate,
                OnSale = bag.OnSale,
                CategoryId = bag.CategoryId,
                BrandId = bag.BrandId,
                ExistingPicture = bag.Picture,
                Stocks = bag.Stocks.ToList()
            };

            return PartialView("_Edit", model);
        }
        //[Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
       
        public async Task<ActionResult> Edit(BagEditModel model)
        {
            if (ModelState.IsValid)
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // 1. Find existing Bag
                        var bag = await db.Bags.FindAsync(model.BagId);
                        if (bag == null)
                        {
                            return Json(new { success = false, message = "Bag not found." });
                        }

                        // 2. Handle Image (replace if new file uploaded)
                        if (model.Picture != null)
                        {
                            string extension = Path.GetExtension(model.Picture.FileName);
                            string fileName = Guid.NewGuid().ToString() + extension;
                            string path = Path.Combine(Server.MapPath("~/Images"), fileName);
                            model.Picture.SaveAs(path);

                            bag.Picture = fileName;
                        }

                        // 3. Update Master Record
                        bag.Name = model.Name;
                        bag.ManufactureDate = model.ManufactureDate;
                        bag.OnSale = model.OnSale;
                        bag.BrandId = model.BrandId;
                        bag.CategoryId = model.CategoryId;

                        db.Entry(bag).State = EntityState.Modified;
                        await db.SaveChangesAsync();

                        // 4. Update Detail Records (Stocks via Stored Procedure)
                        if (model.Stocks != null && model.Stocks.Any())
                        {
                            // First, clear old stocks (optional, depends on your design)
                            await db.Database.ExecuteSqlCommandAsync(
                                @"DELETE FROM Stocks WHERE BagId = @bagId",
                                new SqlParameter("@bagId", bag.BagId)
                            );

                            // Then re-insert updated stocks
                            foreach (var stock in model.Stocks)
                            {
                                await db.Database.ExecuteSqlCommandAsync(
                                    @"EXEC spInsertStock @color, @price, @quantity, @bagId",
                                    new SqlParameter("@color", (int)stock.Color),
                                    new SqlParameter("@price", stock.Price),
                                    new SqlParameter("@quantity", stock.Quantity),
                                    new SqlParameter("@bagId", bag.BagId)
                                );
                            }
                        }

                        transaction.Commit();

                        // RETURN JSON SUCCESS
                        return Json(new { success = true, message = "Bag Updated Successfully!" });
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return Json(new { success = false, message = ex.Message });
                    }
                }
            }

            // Validation Failed
            return Json(new { success = false, message = "Please check your inputs." });
        }
        //[Authorize(Roles = "Admin")]
        
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var bag = await db.Bags.FindAsync(id);
            if (bag == null) return HttpNotFound();
            return PartialView("_Delete", bag);
        }
        //[Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]       
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var bag = await db.Bags.FindAsync(id);
            db.Bags.Remove(bag);
            await db.SaveChangesAsync(); 
            return Json(new { success = true, message = "Deleted Successfully!" });
        }

    }
}