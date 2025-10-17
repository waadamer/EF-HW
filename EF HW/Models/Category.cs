using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace EF_HW.Models
{
    internal class Category
    {
        [Key]
        public int CatId { get; set; }
        public string Name { get; set; }
        public List<Product> Products { get; set; }=new List<Product>();    
    }
}
