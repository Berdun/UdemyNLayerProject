using CvReferans.Core.Models;
using CvReferans.Core.UnitOfWorks;
using CvReferans.WebWithoutAPI.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CvReferans.WebWithoutAPI.Areas.Admin.Controllers
{
   [Area("Admin")]
   public class ProductController : Controller
   {
      private readonly IUnitOfWork _unitOfWork;

      public ProductController(IUnitOfWork unitOfWork)
      {
         _unitOfWork = unitOfWork;
      }
      public async Task<IActionResult> Index()
      {
         var product = new List<Product>();
         product = (List<Product>)await _unitOfWork.Products.GetAllAsync();
         return View(product);
      }

      public async Task<IActionResult> Upsert(int? id)
      {
         IEnumerable<Category> categories = await _unitOfWork.Categories.GetAllAsync();
         Product product = new Product();
         if (id == null)
         {
            //this is for create
            return View(product);
         }

         //this is for edit

         product = await _unitOfWork.Products.GetByIdAsync(id.GetValueOrDefault());

         ProductWithCategoryVM productWithCategoryVM = new ProductWithCategoryVM()
         {
            Product = new Product(),
            CategoriesList = categories.Select(i => new SelectListItem
            {
               Text = i.Name,
               Value = i.Id.ToString()
            }),
         };
         productWithCategoryVM.Product = product;
         if (product == null)
         {
            return NotFound();
         }
         
         return View(productWithCategoryVM);

      }

      [HttpPost]
      [ValidateAntiForgeryToken]
      public async Task<IActionResult> Upsert(Product product)
      {
         if (ModelState.IsValid)
         {
            if (product.Id == 0)
            {
               await _unitOfWork.Products.AddAsync(product);

            }
            else
            {
               _unitOfWork.Products.Update(product);
            }
            await _unitOfWork.CommitAsync();
            return RedirectToAction(nameof(Index));
         }
         return View(product);
      }

      [HttpDelete]
      public async Task<IActionResult> DeleteReal(int id)
      {
         var objFromDb = await _unitOfWork.Products.GetByIdAsync(id);
         if (objFromDb == null)
         {
            TempData["Error"] = "Error deleting Products";
            return RedirectToAction(nameof(Index));
         }

         _unitOfWork.Products.Remove(objFromDb);
         _unitOfWork.Commit();

         TempData["Success"] = "Product successfully deleted";
         return RedirectToAction(nameof(Index));
      }
   }
}
