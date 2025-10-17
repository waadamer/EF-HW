using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace EF_HW.Models
{
    internal class Product
    {
       public int Id { get; set; }
        [Column(TypeName="varchar(50)")]
        public string Name { get; set; }
        public int price { get; set; }
        public string Description { get; set; }

        public int? Rate { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
