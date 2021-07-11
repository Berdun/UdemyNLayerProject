using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyNLayerProject.Core.Models;

namespace UdemyNLayerProject.Core.Services
{
    public interface IProductService:IService<Product>
    {
        Task<Product> GetWithCategoryByIdAsync(int productId);
        /*Servicede Veri tabanı ile alakalı olmayan işlemlerde yapabiliriz Repositoryler sadece veri tabanı işlmleri yazılır*/
        // bool ControlInnerBarcode(Product product);
    }
}
