using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CvReferans.Core.Models;
using CvReferans.Core.Repositories;

namespace CvReferans.Data.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        //private AppDbContext _appDbContext;
        private AppDbContext _appDbContext { get => _context as AppDbContext; }
        public ProductRepository(AppDbContext context) : base(context) //AppDbContext Genelde DbContext Gelir ama patlamasın diyeşimdilik AppDbContext verdi sanırım  //base deki yani Miras alınan yerdeki context e göndermek için base
        {
        }

        public async Task<Product> GetWithCategoryByIdAsync(int productId)
        {
            return await _appDbContext.Products.Include(x => x.Category).SingleOrDefaultAsync(x => x.Id == productId);
        }

    }
}
