using Application.DTOs.Common;
using Application.DTOs.Identity.User;
using Domain.Entities.Identity;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories.Identity
{
    /// <summary>
    /// واسط ریپازیتوری کاربر (User)
    /// مسئولیت عملیات CRUD و کوئری‌های مرتبط با کاربران سیستم
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// دریافت کاربران با صفحه‌بندی و فیلتر (مخصوص پنل ادمین)
        /// </summary>
        /// <param name="filter">پارامترهای فیلتر و صفحه‌بندی</param>
        /// <returns>نتیجه صفحه‌بندی شده</returns>
        Task<PagedResult<User>> GetPagedAsync(UserFilterDto filter);

        /// <summary>
        /// دریافت کاربر بر اساس شناسه
        /// </summary>
        /// <param name="id">شناسه کاربر</param>
        /// <returns>کاربر یافت شده یا null</returns>
        Task<User?> GetByIdAsync(long id);

        /// <summary>
        /// دریافت کاربر بر اساس شناسه شخص
        /// </summary>
        /// <param name="personId">شناسه شخص</param>
        /// <returns>کاربر یافت شده یا null</returns>
        Task<User?> GetByPersonIdAsync(long personId);

        /// <summary>
        /// دریافت کاربر بر اساس توکن نوسازی (Refresh Token)
        /// </summary>
        /// <param name="refreshToken">مقدار توکن نوسازی</param>
        /// <returns>موجودیت کاربر یا null در صورت عدم یافتن</returns>
        Task<User?> GetByRefreshTokenAsync(string refreshToken);

        /// <summary>
        /// دریافت کاربر بر اساس شماره موبایل، همراه با بارگذاری صریح نقش‌ها (برای بررسی دسترسی ادمین)
        /// </summary>
        /// <param name="mobile">شماره موبایل</param>
        /// <returns>کاربر یافت شده به همراه لیست نقش‌ها، یا null</returns>
        Task<User?> GetByMobileWithRolesAsync(string mobile);

        /// <summary>
        /// دریافت کاربر بر اساس شناسه، همراه با بارگذاری صریح نقش‌ها
        /// </summary>
        /// <param name="id">شناسه کاربر</param>
        /// <returns>کاربر یافت شده به همراه لیست نقش‌ها، یا null</returns>
        Task<User?> GetByIdWithRolesAsync(long id);

        /// <summary>
        /// افزودن یک نقش به کاربر
        /// </summary>
        /// <param name="userId">شناسه کاربر</param>
        /// <param name="roleId">شناسه نقش</param>
        /// <param name="createBy">شناسه کاربر ایجادکننده</param>
        Task AddRoleToUserAsync(long userId, long roleId, long createBy);

        /// <summary>
        /// حذف یک نقش از کاربر
        /// </summary>
        /// <param name="userId">شناسه کاربر</param>
        /// <param name="roleId">شناسه نقش</param>
        Task RemoveRoleFromUserAsync(long userId, long roleId);

        /// <summary>
        /// بررسی وجود یک نقش برای کاربر
        /// </summary>
        /// <param name="userId">شناسه کاربر</param>
        /// <param name="roleId">شناسه نقش</param>
        /// <returns>در صورت وجود ارتباط، true و در غیر این صورت false</returns>
        Task<bool> HasRoleAsync(long userId, long roleId);

        /// <summary>
        /// افزودن کاربر جدید
        /// </summary>
        /// <param name="user">موجودیت کاربر</param>
        Task AddAsync(User user);

        /// <summary>
        /// به‌روزرسانی کاربر موجود
        /// </summary>
        /// <param name="user">موجودیت کاربر با تغییرات</param>
        void Update(User user);

        /// <summary>
        /// ذخیره تغییرات در دیتابیس
        /// </summary>
        Task SaveChangesAsync();
    }
}