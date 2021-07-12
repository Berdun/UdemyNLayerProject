using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UdemyNLayerProject.Web.DTO;
using UdemyNLayerProject.Core.Services;
using UdemyNLayerProject.Core.Models;
using UdemyNLayerProject.Web.Filters;

namespace UdemyNLayerProject.Web.Controllers
{
   public class CategoriesController : Controller
   {
      private readonly ICategoryService _categoryService;
      private readonly IMapper _mapper;

      public CategoriesController(ICategoryService categoryService,IMapper mapper)
      {
         _categoryService = categoryService;
         _mapper = mapper;
      }

      public async Task<IActionResult> Index()
      {
         var category = await _categoryService.GetAllAsync();

         return View(_mapper.Map<IEnumerable<CategoryDto>>(category));
      }

      public IActionResult Create()
      {
         return View();
      }

      [HttpPost]
      public async Task<IActionResult> Create(CategoryDto categoryDto)
      {
         await _categoryService.AddAsync(_mapper.Map<Category>(categoryDto));
         return RedirectToAction("Index");
      }

      public async Task<IActionResult> Update(int Id)
      {
         var category = await _categoryService.GetByIdAsync(Id);
         return View(_mapper.Map<CategoryDto>(category));
      }

      [HttpPost]
      public IActionResult Update(CategoryDto categoryDto)
      {
         _categoryService.Update(_mapper.Map<Category>(categoryDto));
         return RedirectToAction("Index");
      }

      [ServiceFilter(typeof(NotFoundFilter))]
     public IActionResult Delete(int id)
      {
         var category = _categoryService.GetByIdAsync(id).Result;
         _categoryService.Remove(category);
         return RedirectToAction("Index");
      }


   }
}
