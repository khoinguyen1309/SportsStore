using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SportsStore.Domain;

namespace SportsStore.Infrastructure
{
    public class FakeProductRepository : IProductRepository
    {
        public IQueryable<Product> Products => new List<Product>
        {
            new Product { Name = "Football", Description = "FIFA-approved size and weight", Price = 25, Category = "Soccer", ImageUrl = "/images/football.png" },
            new Product { Name = "Surf Board", Description = "A board for riding the waves", Price = 179, Category = "Surfing", ImageUrl = "/images/surfboard.png" },
            new Product { Name = "Running Shoes", Description = "Comfortable and stylish running shoes", Price = 95, Category = "Running", ImageUrl = "/images/runningshoes.png" },
            new Product { Name = "Kayak", Description = "A boat for one person", Price = 275, Category = "Watersports", ImageUrl = "/images/kayak.png" },
            new Product { Name = "Corner Flags", Description = "Give your playing field a professional touch", Price = 34.95m, Category = "Soccer", ImageUrl = "/images/cornerflags.png" },
        }.AsQueryable<Product>();
    }
}