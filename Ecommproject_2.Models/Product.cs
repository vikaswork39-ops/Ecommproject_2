using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommproject_2.Models
{
    public class Product
    {
        public int id { get; set; }
        [Required]
        public string title { get; set; }
        [Required]
        public string description { get; set; }
        [Required]
        public string author { get; set; }
        [Required]
        public string isbn { get; set; }
        [Required]
        [Range(1, 1000)]
        public double listprice { get; set; }//600
        [Required]
        [Range(1, 1000)]
        public double price { get; set; }//550
        [Required]
        [Range(1, 1000)]
        public double price50 { get; set; }//500
        [Required]
        [Range(1, 1000)]
        public double price100 { get; set; }//450
        [Display(Name = "image url")]
        public string imageurl { get; set; }
        [Required]
        [Display(Name = "Category")]
        public int Categoryid { get; set; }
        public Category category { get; set; }
        [Required]
        [Display(Name = "CoverType")]
        public int CoverTypeid { get; set; }
        public CoverType coverType { get; set; }
    }
}
