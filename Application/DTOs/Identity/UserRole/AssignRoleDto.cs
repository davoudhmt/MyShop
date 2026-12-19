namespace Application.DTOs.Identity.UserRole
{
    /// <summary>
    /// DTO برای تخصیص یک نقش به یک کاربر
    /// </summary>
    public class AssignRoleDto
    {
        /// <summary>
        /// نام نقش (مثلاً "Admin" یا "Seller") برای ردیابی بهتر در لاگ‌ها
        /// </summary>
        public string RoleName { get; set; } = string.Empty;
    }
}   