namespace FuelDelivery.Domain.Enums
{
    public static class OtpPurpose
    {
        public const string EmailVerification = "email_verification";
        public const string PasswordReset = "password_reset";
        public const string PhoneVerification = "phone_verification";
    }

    public static class RevokeReason
    {
        public const string Logout = "logout";
        public const string PasswordChange = "password_change";
        public const string Replaced = "replaced";
        public const string Admin = "admin";
    }

    public static class AuthProvider
    {
        public const string Google = "Google";
        public const string Microsoft = "Microsoft";
    }

    public static class SystemRoles
    {
        public const string SuperAdmin = "SuperAdmin";
        public const string Admin = "Admin";
        public const string User = "User";
        public const string Driver = "Driver";
    }

    public static class PolicyNames
    {
        public const string RequireSuperAdmin = "RequireSuperAdmin";
        public const string RequireAdmin = "RequireAdmin";
        public const string RequireDriver = "RequireDriver";
    }
}
