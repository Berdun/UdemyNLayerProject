using CvReferans.Core.Models;
using CvReferans.Core.UnitOfWorks;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CvReferans.WebWithoutAPI.Areas.Admin.Controllers
{
   [Area("Admin")]
   public class CategoryController : Controller
   {
      private readonly IUnitOfWork _unitOfWork;

      public CategoryController( IUnitOfWork unitOfWork)
      {
         _unitOfWork = unitOfWork;
      }

      public async Task<IActionResult> Index()
      {
         var category = new List<Category>();
         category = (List<Category>) await _unitOfWork.Categories.GetAllAsync();
         return View(category);
      }

      public async Task<IActionResult> Upsert(int? id)
      {
         Category category = new Category();
         if (id == null)
         {
            //this is for create
            return View(category);
         }
         //this is for edit
         category = await _unitOfWork.Categories.GetByIdAsync(id.GetValueOrDefault());
         if (category == null)
         {
            return NotFound();
         }
         return View(category);

      }

      [HttpPost]
      [ValidateAntiForgeryToken]
      public async Task<IActionResult> Upsert(Category category)
      {
         if (ModelState.IsValid)
         {
            if (category.Id == 0)
            {
               await _unitOfWork.Categories.AddAsync(category);

            }
            else
            {
               _unitOfWork.Categories.Update(category);
            }
            await _unitOfWork.CommitAsync();
            return RedirectToAction(nameof(Index));
         }
         return View(category);
      }

      [HttpDelete]
      public async Task<IActionResult> DeleteReal(int id)
      {
         var objFromDb = await _unitOfWork.Categories.GetByIdAsync(id);
         if (objFromDb == null)
         {
            TempData["Error"] = "Error deleting Category";
            return RedirectToAction(nameof(Index));
         }

          _unitOfWork.Categories.Remove(objFromDb);
         _unitOfWork.Commit();

         TempData["Success"] = "Category successfully deleted";
         return RedirectToAction(nameof(Index));
      }

   }
}
