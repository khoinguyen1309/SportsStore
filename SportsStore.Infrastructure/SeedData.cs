using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SportsStore.Domain;

namespace SportsStore.Infrastructure
{
    public static class SeedData
    {
        public static void EnsurePopulated(IApplicationBuilder app)
        {
            ApplicationDbContext context = app.ApplicationServices
                .CreateScope().ServiceProvider
                .GetRequiredService<ApplicationDbContext>();
            if (context.Database.GetPendingMigrations().Any())
            {
                context.Database.Migrate();
            }


            if (!context.Products.Any())
            {
                context.Products.AddRange(
                    new Product
                    {
                        Name = "Football",
                        Description = "FIFA-approved size and weight",
                        Price = 25,
                        Category = "Soccer",
                        ImageUrl = "/images/football.png"
                    },
                    new Product
                    {
                        Name = "Surf Board",
                        Description = "A board for riding the waves",
                        Price = 179,
                        Category = "Surfing",
                        ImageUrl = "/images/surfboard.png"
                    },
                    new Product
                    {
                        Name = "Running Shoes",
                        Description = "Comfortable and stylish running shoes",
                        Price = 95,
                        Category = "Running",
                        ImageUrl = "/images/runningshoes.png"
                    },
                    new Product
                    {
                        Name = "Kayak",
                        Description = "A boat for one person",
                        Price = 275,
                        Category = "Watersports",
                        ImageUrl = "/images/kayak.png"
                    },
                    new Product
                    {
                        Name = "Corner Flags",
                        Description = "Give your playing field a professional touch",
                        Price = 34.95m,
                        Category = "Soccer",
                        ImageUrl = "/images/cornerflags.png"
                    }
                );

                
                context.SaveChanges();
            }
        }
    }
}