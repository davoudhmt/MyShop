namespace Application.DTOs.Identity.Auth
{
    /// <summary>
    /// داده‌های ورودی برای تنظیم رمز عبور در اولین ورود (زمانی که کاربر رمز عبور ندارد)
    /// </summary>
    public class SetFirstPasswordDto
    {
        /// <summary>
        /// شماره موبایل کاربر
        /// </summary>
        public string Mobile { get; set; } = string.Empty;

        /// <summary>
        /// رمز عبور جدید (PlainText)
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// تکرار رمز عبور (برای اطمینان از صحت ورودی)
        /// </summary>
        public string ConfirmPassword { get; set; } = string.Empty;

        /// <summary>
        /// توکن موقت (StepToken) دریافت شده از مرحله تأیید OTP
        /// </summary>
        public string StepToken { get; set; } = string.Empty;
    }
}