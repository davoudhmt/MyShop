namespace Application.DTOs.Identity.Role
{
    /// <summary>
    /// DTO برای تخصیص یک مجوز به یک نقش
    /// </summary>
    public class AssignPermissionDto
    {
        /// <summary>
        /// نام مجوز (کلید دسترسی مثل "products.view")
        /// </summary>
        public string PermissionName { get; set; } = string.Empty;
    }
}