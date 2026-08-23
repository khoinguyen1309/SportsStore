using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SportsStore.Domain;


namespace SportsStore.Infrastructure
{
    public class EFProductRepository:IProductRepository
        
    {
        private ApplicationDbContext _context;
        public EFProductRepository(ApplicationDbContext ctx)
        {
            _context = ctx;
        }
        public IQueryable<Product> Products =>_context.Products;

    }
}
