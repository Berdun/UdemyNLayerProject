using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace UdemyNLayerProject.API.DTO
{
   public class CategoryWithProductsDto :CategoryDto
   {     
      public ICollection<ProductDto> Products { get; set; }
   }
}
