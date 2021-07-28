using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UdemyNLayerProject.WinFormUI
{
   public class ProductWithCategory:ProductDto
   {
      public CategoryDto Category { get; set; } //Burdaki isim (Category) gercek modeldeki(Product.cs) ile aynı yazılmalı yoksa mapping çalışmaz
   }
}
