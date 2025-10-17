using EF_HW.Data;
using EF_HW.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EF_HW
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext context = new ApplicationDbContext();
            var category = new Category()
            {
                Name = "Cat 1",
            };

            var products = new Product()
            {
                Name = "Product1",
                price = 10,
                Description = "This is Product 1",
                Rate = 10,
                CategoryId = 1,
                Category = category
            };
            context.Products.Add(products);
            context.Categories.Add(category);
            context.SaveChanges();
        }
    }
}
