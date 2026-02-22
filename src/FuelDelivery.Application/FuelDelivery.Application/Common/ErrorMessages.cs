namespace FuelDelivery.Application.Common
{
    public static class ErrorMessages
    {
        public const string InvalidCredentials = "Invalid email/username or password.";
        public const string UserNotFound = "User not found.";
        public const string EmailAlreadyExists = "An account with this email already exists.";
        public const string UsernameAlreadyExists = "This username is already taken.";
        public const string OtpExpired = "The OTP has expired. Please request a new one.";
        public const string OtpInvalid = "The OTP entered is incorrect.";
        public const string OtpMaxAttempts = "Too many failed OTP attempts. Please request a new OTP.";
        public const string AccountNotVerified = "Please verify your email address before logging in.";
        public const string AccountLocked = "Your account is locked. Please try again later.";
        public const string AccountInactive = "Your account has been deactivated.";
        public const string UnauthorizedAccess = "You are not authorized to perform this action.";
        public const string ForbiddenAccess = "Access to this resource is forbidden.";
        public const string TokenExpired = "The token has expired.";
        public const string InvalidToken = "The token is invalid.";
        public const string RefreshTokenInvalid = "Invalid or expired refresh token.";
        public const string RoleModificationDenied = "SuperAdmin role cannot be self-modified or removed.";
        public const string SocialTokenInvalid = "Could not validate the external provider token.";
        public const string UnsupportedProvider = "The specified authentication provider is not supported.";
        public const string RegistrationFailed = "Registration failed. Please try again.";
        public const string OtpSendFailed = "Failed to send OTP email. Please try again.";
    }

    public class AppException : Exception
    {
        public AppException(string message) : base(message) { }
    }

    public class ValidationExceptions : AppException
    {
        public IEnumerable<string> Errors { get; }
        public ValidationExceptions(string message, IEnumerable<string>? errors = null)
            : base(message) => Errors = errors ?? [];
    }

    public class UnauthorizedException : AppException
    {
        public UnauthorizedException(string message = ErrorMessages.UnauthorizedAccess)
            : base(message) { }
    }

    public class ForbiddenException : AppException
    {
        public ForbiddenException(string message = ErrorMessages.ForbiddenAccess)
            : base(message) { }
    }

    public class NotFoundException : AppException
    {
        public NotFoundException(string message = ErrorMessages.UserNotFound)
            : base(message) { }
    }

    public class ConflictException : AppException
    {
        public ConflictException(string message) : base(message) { }
    }
}
