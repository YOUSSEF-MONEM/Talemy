// IBaseRepository.cs
using Talemy.Core.EntityInterfacesSupport;

namespace Talemy.Core.IRepositories
{
    public interface IBaseRepository<T> where T : class, IEntity
    {
        /// <summary>جلب entity بالـ Id</summary>
        Task<T?> GetByIdAsync(int id);

        /// <summary>جلب كل الـ entities مع pagination</summary>
        Task<IReadOnlyList<T>> GetAllAsync(int page = 1, int pageSize = 20);

        /// <summary>إضافة entity جديدة</summary>
        Task AddAsync(T entity);

        /// <summary>تعديل entity موجودة</summary>
        void Update(T entity);

        /// <summary>حذف entity</summary>
        void Delete(T entity);
    }
}