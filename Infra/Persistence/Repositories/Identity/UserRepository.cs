using Application.DTOs.Common;
using Application.DTOs.Identity.User;
using Application.Interfaces.Repositories.Identity;
using Domain.Entities.Identity;
using Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Infra.Persistence.Repositories.Identity
{
    /// <summary>
    /// پیاده‌سازی ریپازیتوری کاربر (User) با استفاده از Entity Framework Core
    /// </summary>
    public class UserRepository : IUserRepository
    {
        private readonly MyShopDbContext _db;

        /// <summary>
        /// سازنده ریپازیتوری کاربر
        /// </summary>
        /// <param name="db">کانتکست دیتابیس</param>
        public UserRepository(MyShopDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// دریافت کاربران با صفحه‌بندی و فیلتر
        /// </summary>
        public async Task<PagedResult<User>> GetPagedAsync(UserFilterDto filter)
        {
            var query = _db.Users.AsNoTracking().AsQueryable();

            // ===== فیلتر جستجو =====
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.Trim();

                query = query.Where(u =>
                    (!string.IsNullOrEmpty(u.Person.FirstName) && u.Person.FirstName.Contains(searchTerm)) ||
                    (!string.IsNullOrEmpty(u.Person.LastName) && u.Person.LastName.Contains(searchTerm)) ||
                    (u.Person.Mobile != null && u.Person.Mobile.Value.Contains(searchTerm))
                );
            }

            // ===== فیلتر وضعیت =====
            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                if (System.Enum.TryParse<Domain.Enums.EntityStatus>(filter.Status, true, out var status))
                {
                    query = query.Where(u => u.Status == status);
                }
            }

            // ===== شمارش کل =====
            var totalCount = await query.CountAsync();

            // ===== اعتبارسنجی و تنظیم صفحه‌بندی =====
            var pageNumber = filter.PageNumber < 1 ? 1 : filter.PageNumber;
            var pageSize = filter.PageSize < 1 ? 10 : filter.PageSize;

            // ===== دریافت آیتم‌های صفحه فعلی =====
            var items = await query
                .Include(u => u.Person) // بارگذاری Person برای دسترسی به نام و موبایل
                .OrderBy(u => u.Person.LastName ?? "") // جلوگیری از هشدار Null در OrderBy
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<User>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        /// <summary>
        /// دریافت کاربر بر اساس شناسه
        /// </summary>
        public async Task<User?> GetByIdAsync(long id)
        {
            return await _db.Users
                .AsNoTracking()
                .Include(u => u.Person)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        /// <summary>
        /// دریافت کاربر بر اساس شناسه شخص
        /// </summary>
        public async Task<User?> GetByPersonIdAsync(long personId)
        {
            return await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.PersonId == personId);
        }

        /// <summary>
        /// دریافت کاربر بر اساس توکن نوسازی
        /// </summary>
        public async Task<User?> GetByRefreshTokenAsync(string refreshToken)
        {
            return await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
        }

        /// <summary>
        /// دریافت کاربر بر اساس شماره موبایل، همراه با بارگذاری صریح نقش‌ها
        /// </summary>
        public async Task<User?> GetByMobileWithRolesAsync(string mobile)
        {
            return await _db.Users
                .AsNoTracking()
                .Include(u => u.Person)
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Person.Mobile.Value == mobile);
        }

        /// <summary>
        /// دریافت کاربر بر اساس شناسه، همراه با بارگذاری صریح نقش‌ها
        /// </summary>
        public async Task<User?> GetByIdWithRolesAsync(long id)
        {
            return await _db.Users
                .AsNoTracking()
                .Include(u => u.Person)
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        /// <summary>
        /// افزودن یک نقش به کاربر
        /// </summary>
        public async Task AddRoleToUserAsync(long userId, long roleId, long createBy)
        {
            var exists = await _db.UserRoles
                .AnyAsync(ur => ur.UserId == userId && ur.RoleId == roleId);

            if (!exists)
            {
                var userRole = new UserRole(createBy, userId, roleId);
                await _db.UserRoles.AddAsync(userRole);
                await _db.SaveChangesAsync();
            }
        }

        /// <summary>
        /// حذف یک نقش از کاربر
        /// </summary>
        public async Task RemoveRoleFromUserAsync(long userId, long roleId)
        {
            var userRole = await _db.UserRoles
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);

            if (userRole is not null)
            {
                _db.UserRoles.Remove(userRole);
                await _db.SaveChangesAsync();
            }
        }

        /// <summary>
        /// بررسی وجود یک نقش برای کاربر
        /// </summary>
        public async Task<bool> HasRoleAsync(long userId, long roleId)
        {
            return await _db.UserRoles
                .AsNoTracking()
                .AnyAsync(ur => ur.UserId == userId && ur.RoleId == roleId);
        }

        /// <summary>
        /// افزودن کاربر جدید
        /// </summary>
        public async Task AddAsync(User user)
        {
            await _db.Users.AddAsync(user);
        }

        /// <summary>
        /// به‌روزرسانی کاربر موجود
        /// </summary>
        public void Update(User user)
        {
            _db.Users.Update(user);
        }

        /// <summary>
        /// ذخیره تغییرات در دیتابیس
        /// </summary>
        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}