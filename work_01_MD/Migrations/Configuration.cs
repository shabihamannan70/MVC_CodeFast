namespace work_01_MD.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using work_01_MD.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<work_01_MD.Models.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(work_01_MD.Models.ApplicationDbContext db)
        {
            db.Brands.AddRange(new Brand[]
              {
                new Brand{BrandName="Chanel"},
                new Brand{BrandName="Dior"}
              });
            db.Categories.AddRange(new Category[]
            {
                new Category{CategoryName="Totes"},
                new Category{CategoryName="Backpacks"}
            });
            db.SaveChanges();
            var catTotes = db.Categories.FirstOrDefault(c => c.CategoryName == "Totes");
            var brandChanel = db.Brands.FirstOrDefault(b => b.BrandName == "Chanel");
            Bag s = new Bag
            {
                Name = "The New Style Large-Capacity Shoulder Bag",
                CategoryId = catTotes.CategoryId,
                BrandId = brandChanel.BrandId,
                ManufactureDate = new DateTime(2025, 1, 1),
                OnSale = true,
                Picture = "1.jpg"
            };
            s.Stocks.Add(new Stock { Color = Models.Color.Brown, Quantity = 10, Price = 1500 });
            s.Stocks.Add(new Stock { Color = Models.Color.Apricot, Quantity = 10, Price = 950 });
            db.Bags.AddOrUpdate(b => b.Name, s);
            db.SaveChanges();
        }
    }
}
