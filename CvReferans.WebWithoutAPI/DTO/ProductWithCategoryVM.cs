using CvReferans.Core.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CvReferans.WebWithoutAPI.DTO
{
   public class ProductWithCategoryVM
   {
      public Product Product { get; set; }
      public IEnumerable<SelectListItem> CategoriesList { get; set; }
   }
}
