using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace work_01_MD.Models.ViewModels
{
    public class BagEditModel
    {
        public int BagId { get; set; }
        [Required, StringLength(50)]
        public string Name { get; set; }
        [Required, Column(TypeName = "date"), Display(Name = "Manufacture Date"), DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime ManufactureDate { get; set; }
        public bool OnSale { get; set; }
        public HttpPostedFileBase Picture { get; set; }
        public string ExistingPicture { get; set; }

        [Display(Name = "Category")]
        public int CategoryId { get; set; }
        [Display(Name = "Brand")]
        public int BrandId { get; set; }

        public List<Stock> Stocks { get; set; } = new List<Stock>();
    }
}