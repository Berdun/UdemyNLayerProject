using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace UdemyNLayerProject.Core.Services
{
    public interface IService<TEntity> where TEntity:class
    {
        /*
         IService Ile IRepository Aynı ancak bunun amacı ilerde 
        bir oracle veritabanı kullanılacak olursa örneğin,
        sadece Irepository değiştirilmesi yereli olacak çünki service 
        Irepository ile iletişimli olacak o yüzden
        Iservice değiştirilmesine gerek kalmayacak
        Ayrıca API direk repositoryle haberleşmemeli bu yüzdende gerekli
         */
        Task<TEntity> GetByIdAsync(int Id);

        Task<IEnumerable<TEntity>> GetAllAsync();
        //Find(x=>x.id ==1)
        Task<IEnumerable<TEntity>> Where(Expression<Func<TEntity, bool>> predIcate);
        //category.SingleOrDefault(x=>x.name="kalem")
        Task<TEntity> SingleOrDefaultAsync(Expression<Func<TEntity, bool>> predIcate);

        Task<TEntity> AddAsync(TEntity entity);

        Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities);
        void Remove(TEntity entity);
        void RemoveRange(IEnumerable<TEntity> entites);

        TEntity Update(TEntity entity);
    }
}
