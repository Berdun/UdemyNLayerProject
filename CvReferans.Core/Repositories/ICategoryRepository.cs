using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CvReferans.Core.Models;

namespace CvReferans.Core.Repositories
{
    public interface ICategoryRepository:IRepository<Category>
    {
        //Bu sadece Category e ozgu ornek bir metod
        Task<Category> GetWithProductsByIdAsync(int categoryId);
    }
}
