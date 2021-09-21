using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CvReferans.API.DTO;
using CvReferans.Core.Models;

namespace CvReferans.API.Mapping
{
   public class MapProfile : Profile
   {
      public MapProfile()
      {
         CreateMap<Category, CategoryDto>();
         CreateMap<CategoryDto, Category>();

         CreateMap<CategoryWithProductsDto, Category>();
         CreateMap<Category, CategoryWithProductsDto>();

         CreateMap<Product, ProductDto>();
         CreateMap<ProductDto, Product>();

         CreateMap<Product, ProductWithCategory>();
         CreateMap<ProductWithCategory, Product>();
         

      }
   }
}
