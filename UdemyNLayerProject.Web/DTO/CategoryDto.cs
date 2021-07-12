using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace UdemyNLayerProject.Web.DTO
{
   public class CategoryDto
   {
      public int Id { get; set; }
      [Required(ErrorMessage ="{0} Alanı Bos geçilemez")]
      public string Name { get; set; }
   }
}
