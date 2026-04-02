using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Data.Entity;
using System.Web;

namespace work_01_MD.Models
{
    public enum Color { White,Black, Claret, Apricot,Brown }
    public class Category
    {
        public int CategoryId { get; set; }
        [Required, StringLength(50), Display(Name = "Category Name")]
        public string CategoryName { get; set; }
        //nev
        public virtual ICollection<Bag> Bags { get; set; } = new List<Bag>();
    }
    public class Brand
    {
        public int BrandId { get; set; }
        [Required, StringLength(50), Display(Name = "Brand Name")]
        public string BrandName { get; set; }
        public virtual ICollection<Bag> Bags { get; set; } = new List<Bag>();

    }
    public class Bag
    {
        public int BagId { get; set; }
        [Required, StringLength(50)]
        public string Name { get; set; }
        [Required, Column(TypeName = "date"), Display(Name = "Manufacture Date"), DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime ManufactureDate { get; set; }
        public bool OnSale { get; set; }
        public string Picture { get; set; }
        //fk
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        [ForeignKey("Brand")]
        public int BrandId { get; set; }
        //nev
        public virtual Category Category { get; set; }
        public virtual Brand Brand { get; set; }
        public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();
    }
    public class Stock
    {
        public int StockId { get; set; }
        public Color Color { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        [Required, ForeignKey("Bag")]
        public int BagId { get; set; }
        //
        public virtual Bag Bag { get; set; }
    }
}