using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using UdemyNLayerProject.Core.Models;
using UdemyNLayerProject.Core.Repositories;
using UdemyNLayerProject.Core.Services;
using UdemyNLayerProject.Core.UnitOfWorks;

namespace UdemyNLayerProject.Service.Services
{
   public class ProductService : Service<Product>, IProductService
   {
      //Bu aralık değişiklikten sonra eklendi BAŞLANGIC
      public ProductService(IUnitOfWork unitOfWork, IRepository<Product> repository) : base(unitOfWork, repository)
      {
      }

      public async Task<Product> GetWithCategoryByIdAsync(int productId)
      {
        return await _unitOfWork.Products.GetWithCategoryByIdAsync(productId);
      }
      //Bu aralık değişiklikten sonra eklendi BİTİŞ


      //OKU BAŞLANGIC 

      //public class ProductService : IProductService bu ibareyi silip yukarıdaki gibi değiştirdik
      //Aşağıdakilerin hepsini sildi çünki bgunları service.cs içersinde yazınca buna gerek kalmadı,

      //OKU BİTTİ

      //private readonly IUnitOfWork _unitOfWork;

      //public ProductService(IUnitOfWork unitOfWork)
      //{
      //   _unitOfWork = unitOfWork;
      //}

      //public async Task<Product> AddAsync(Product entity)
      //{
      //   await _unitOfWork.Products.AddAsync(entity);
      //   await _unitOfWork.CommitAsync();
      //   return  entity;
      //}

      //public async Task<IEnumerable<Product>> AddRangeAsync(IEnumerable<Product> entities)
      //{
      //   await _unitOfWork.Products.AddRangeAsync(entities);
      //   await _unitOfWork.CommitAsync();
      //   return entities;
      //}

      //public async Task<IEnumerable<Product>> Where(Expression<Func<Product, bool>> predIcate)
      //{
      //  return await _unitOfWork.Products.Where(predIcate);       
      //}

      //public async Task<IEnumerable<Product>> GetAllAsync()
      //{
      //   return await _unitOfWork.Products.GetAllAsync();
      //}

      //public async Task<Product> GetByIdAsync(int Id)
      //{
      //   return await _unitOfWork.Products.GetByIdAsync(Id);
      //}

      //public async Task<Product> GetWithCategoryByIdAsync(int productId)
      //{
      //   return await _unitOfWork.Products.GetWithCategoryByIdAsync(productId);
      //}

      //public void Remove(Product entity)
      //{
      //   _unitOfWork.Products.Remove(entity);
      //}

      //public void RemoveRange(IEnumerable<Product> entites)
      //{
      //   _unitOfWork.Products.RemoveRange(entites);
      //}

      //public async Task<Product> SingleOrDefaultAsync(Expression<Func<Product, bool>> predIcate)
      //{
      //   return await _unitOfWork.Products.SingleOrDefaultAsync(predIcate);
      //}

      //public Product Update(Product entity)
      //{
      //   var updateProduct = _unitOfWork.Products.Update(entity);
      //   _unitOfWork.Commit();
      //   return updateProduct;
      //}

   }
}
