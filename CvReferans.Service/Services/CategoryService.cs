using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CvReferans.Core.Models;
using CvReferans.Core.Repositories;
using CvReferans.Core.Services;
using CvReferans.Core.UnitOfWorks;

namespace CvReferans.Service.Services
{
   public class CategoryService : Service<Category>, ICategoryService
   {

      public CategoryService(IUnitOfWork unitOfWork, IRepository<Category> repository) : base(unitOfWork, repository)
      {
      }

      public async Task<Category> GetWithProductsByIdAsync(int categoryId)
      {
        return await  _unitOfWork.Categories.GetWithProductsByIdAsync(categoryId);
      }
   }
}
