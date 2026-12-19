using Application.DTOs.Common;
using Application.DTOs.Identity.User;
using Application.Interfaces.Repositories.Identity;
using Application.Interfaces.Services;
using Application.Interfaces.Services.Identity;
using Application.Mappings.Identity;
using Domain.Constants;
using Domain.Entities.Identity;
using Domain.Exceptions;
using System.Threading.Tasks;

namespace Application.Services.Identity
{
    /// <summary>
    /// پیاده‌سازی سرویس مدیریت کاربران (User)
    /// این سرویس مسئولیت مدیریت چرخه حیات کاربران، شامل دریافت لیست، جزئیات و حذف منطقی را بر عهده دارد.
    /// </summary>
    public class UserService : IUserService
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IUserRepository _userRepository;

        private readonly IRoleRepository _roleRepository;

        /// <summary>
        /// سازنده سرویس کاربر و مقداردهی وابستگی‌ها
        /// </summary>
        /// <param name="currentUserService">سرویس کاربر جاری</param>
        /// <param name="userRepository">ریپازیتوری کاربر</param>
        public UserService(
            ICurrentUserService currentUserService,
            IUserRepository userRepository,
            IRoleRepository roleRepository)
        {
            _currentUserService = currentUserService;
            _userRepository = userRepository;
            _roleRepository = roleRepository;
        }

        /// <summary>
        /// دریافت لیست صفحه‌بندی شده کاربران بر اساس فیلتر
        /// </summary>
        /// <param name="filter">پارامترهای جستجو و صفحه‌بندی</param>
        /// <returns>نتایج صفحه‌بندی شده به صورت DTO</returns>
        public async Task<PagedResult<UserDto>> GetPagedAsync(UserFilterDto filter)
        {
            var pagedUsers = await _userRepository.GetPagedAsync(filter);

            return new PagedResult<UserDto>
            {
                Items = pagedUsers.Items.ToDtoList(),
                PageNumber = pagedUsers.PageNumber,
                PageSize = pagedUsers.PageSize,
                TotalCount = pagedUsers.TotalCount
            };
        }

        /// <summary>
        /// دریافت کاربر با شناسه
        /// </summary>
        /// <param name="id">شناسه کاربر</param>
        /// <returns>اطلاعات کاربر یا null در صورت عدم وجود</returns>
        public async Task<UserDto?> GetByIdAsync(long id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user?.ToDto();
        }

        /// <summary>
        /// تخصیص یک نقش به کاربر (بر اساس نام نقش)
        /// </summary>
        public async Task AssignRoleAsync(long userId, string roleName)
        {
            // ۱. بررسی وجود کاربر
            var user = await _userRepository.GetByIdAsync(userId);
            if (user is null)
                throw new NotFoundException($"کاربر با شناسه {userId} یافت نشد.", DomainConcept.User, nameof(User.Id));

            // ۲. یافتن نقش بر اساس نام (تبدیل Name به Id)
            var role = await _roleRepository.GetByNameAsync(roleName);
            if (role is null)
                throw new NotFoundException($"نقش با نام '{roleName}' یافت نشد.", DomainConcept.Role, nameof(Role.Name));

            // ۳. بررسی تکراری نبودن تخصیص نقش
            if (await _userRepository.HasRoleAsync(userId, role.Id))
                throw new ConflictException($"نقش '{roleName}' قبلاً به این کاربر تخصیص داده شده است.", DomainConcept.UserRole, nameof(roleName));

            // ۴. افزودن به دیتابیس
            await _userRepository.AddRoleToUserAsync(userId, role.Id, _currentUserService.UserId);
        }

        /// <summary>
        /// حذف یک نقش از کاربر (بر اساس نام نقش)
        /// </summary>
        public async Task RemoveRoleAsync(long userId, string roleName)
        {
            // ۱. بررسی وجود کاربر
            var user = await _userRepository.GetByIdAsync(userId);
            if (user is null)
                throw new NotFoundException($"کاربر با شناسه {userId} یافت نشد.", DomainConcept.User, nameof(User.Id));

            // ۲. یافتن نقش بر اساس نام
            var role = await _roleRepository.GetByNameAsync(roleName);
            if (role is null)
                throw new NotFoundException($"نقش با نام '{roleName}' یافت نشد.", DomainConcept.Role, nameof(Role.Name));

            // ۳. بررسی وجود ارتباط (برای جلوگیری از خطای حذف ناموجود)
            if (!await _userRepository.HasRoleAsync(userId, role.Id))
                throw new NotFoundException($"نقش '{roleName}' به این کاربر تخصیص داده نشده است.", DomainConcept.UserRole, nameof(roleName));

            // ۴. حذف از دیتابیس
            await _userRepository.RemoveRoleFromUserAsync(userId, role.Id);
        }

        /// <summary>
        /// حذف منطقی کاربر
        /// </summary>
        /// <param name="id">شناسه کاربر برای حذف</param>
        public async Task DeleteAsync(long id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user is null)
            {
                throw new NotFoundException($"کاربر با شناسه {id} یافت نشد.", DomainConcept.User, nameof(User.Id));
            }

            // جلوگیری از حذف کاربر جاری توسط خودش
            if (user.Id == _currentUserService.UserId)
            {
                throw new DomainException("امکان حذف کاربر جاری وجود ندارد.", DomainConcept.User, nameof(User.Id));
            }

            user.Delete(_currentUserService.UserId);

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();
        }

        /// <summary>
        /// فعال‌سازی کاربر
        /// </summary>
        /// <param name="id">شناسه کاربر برای فعال‌سازی</param>
        public async Task ActivateAsync(long id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user is null)
                throw new NotFoundException($"کاربر با شناسه {id} یافت نشد.", DomainConcept.User, nameof(User.Id));

            user.Activate(_currentUserService.UserId);
            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();
        }

        /// <summary>
        /// غیرفعال‌سازی کاربر
        /// </summary>
        /// <param name="id">شناسه کاربر برای غیرفعال‌سازی</param>
        public async Task DeactivateAsync(long id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user is null)
                throw new NotFoundException($"کاربر با شناسه {id} یافت نشد.", DomainConcept.User, nameof(User.Id));

            // جلوگیری از غیرفعال‌سازی کاربر جاری توسط خودش (جلوگیری از قفل شدن دسترسی ادمین)
            if (user.Id == _currentUserService.UserId)
            {
                throw new DomainException("امکان غیرفعال‌سازی کاربر جاری وجود ندارد.", DomainConcept.User, nameof(User.Id));
            }

            user.Deactivate(_currentUserService.UserId);
            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();
        }
    }
}