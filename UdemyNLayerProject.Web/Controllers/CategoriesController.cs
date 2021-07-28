using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UdemyNLayerProject.Web.DTO;
using UdemyNLayerProject.Web.Filters;
using UdemyNLayerProject.Web.ApiServices;

namespace UdemyNLayerProject.Web.Controllers
{
   public class CategoriesController : Controller
   {
   
      private readonly CategoryApiService _categoryApiService;
      private readonly IMapper _mapper;

      public CategoriesController(IMapper mapper,CategoryApiService categoryApiService)
      {
       
         _mapper = mapper;
         _categoryApiService = categoryApiService;
      }

      public async Task<IActionResult> Index()
      {
         var category = await _categoryApiService.GetAllAsync();

         return View(_mapper.Map<IEnumerable<CategoryDto>>(category));
      }

      public IActionResult Create()
      {
         return View();
      }

      [HttpPost]
      public async Task<IActionResult> Create(CategoryDto categoryDto)
      {
         await _categoryApiService.AddAsync(categoryDto);
         return RedirectToAction("Index");
      }

      public async Task<IActionResult> Update(int Id)
      {
         var category = await _categoryApiService.GetByIdAsync(Id);
         return View(_mapper.Map<CategoryDto>(category));
      }

      [HttpPost]
      public async Task<IActionResult> Update(CategoryDto categoryDto)
      {
         await _categoryApiService.Update(categoryDto);
         return RedirectToAction("Index");
      }

      [ServiceFilter(typeof(NotFoundFilter))]
     public async Task<IActionResult> Delete(int id)
      {
         //var category = _categoryApiService.GetByIdAsync(id).Result;
         await _categoryApiService.Remove(id);//(category);
         return RedirectToAction("Index");
      }


   }
}
