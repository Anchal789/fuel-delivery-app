using AutoMapper;
using FuelDelivery.Application.Common;
using FuelDelivery.Application.DTOs.Auth;
using FuelDelivery.Application.Interfaces.IRepositories;
using FuelDelivery.Application.Interfaces.IRepositories.AuthRepositories;
using FuelDelivery.Application.Interfaces.IServices.IAuthServices;
using FuelDelivery.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace FuelDelivery.Application.Services.AuthServices;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly IRefreshTokenRepository _refreshTokenRepo;
    private readonly IOtpRepository _otpRepo;
    private readonly IJwtService _jwtService;
    private readonly IOtpService _otpService;
    private readonly IEmailService _emailService;
    private readonly IPasswordHasher<ApplicationUser> _passwordHasher;
    private readonly IMapper _mapper;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepo,
        IRefreshTokenRepository refreshTokenRepo,
        IOtpRepository otpRepo,
        IJwtService jwtService,
        IOtpService otpService,
        IEmailService emailService,
        IPasswordHasher<ApplicationUser> passwordHasher,
        IMapper mapper,
        ILogger<AuthService> logger)
    {
        _userRepo = userRepo;
        _refreshTokenRepo = refreshTokenRepo;
        _otpRepo = otpRepo;
        _jwtService = jwtService;
        _otpService = otpService;
        _emailService = emailService;
        _passwordHasher = passwordHasher;
        _mapper = mapper;
        _logger = logger;
    }

    // ============================================================
    // REGISTER
    // ============================================================
    public async Task<ResponseModel> RegisterAsync(RegisterRequest request)
    {
        if (await _userRepo.GetByEmailAsync(request.Email) is not null)
            throw new ConflictException(ErrorMessages.EmailAlreadyExists);

        if (await _userRepo.GetByUsernameAsync(request.UserName) is not null)
            throw new ConflictException(ErrorMessages.UsernameAlreadyExists);

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = request.UserName,
            Email = request.Email,
            IsActive = false,
            EmailConfirmed = false,
            CreatedAt = DateTimeOffset.UtcNow
        };

        user.PasswordHash =
            _passwordHasher.HashPassword(user, request.Password);

        await _userRepo.AddAsync(user);

        var (plainOtp, otpHash) = _otpService.GenerateOtp();
        var otp = OtpVerification.Create(user.Id, otpHash);

        await _otpRepo.AddAsync(otp);
        await _emailService.SendOtpEmailAsync(user.Email!, user.UserName!, plainOtp);

        return ResponseModel.Ok("Registration successful. Please verify OTP.");
    }

    // ============================================================
    // VERIFY OTP
    // ============================================================
    public async Task<ResponseModel> VerifyOtpAsync(VerifyOtpRequest request)
    {
        var user = await _userRepo.GetByEmailAsync(request.Email)
            ?? throw new NotFoundException();

        var otp = await _otpRepo.GetLatestActiveAsync(user.Id)
            ?? throw new AppException(ErrorMessages.OtpInvalid);

        if (otp.AttemptCount >= 3)
            throw new AppException(ErrorMessages.OtpMaxAttempts);

        if (!_otpService.VerifyOtp(request.Otp, otp.OtpHash))
        {
            await _otpRepo.IncrementAttemptAsync(otp.Id);
            throw new AppException(ErrorMessages.OtpInvalid);
        }

        await _otpRepo.MarkUsedAsync(otp.Id);

        user.EmailConfirmed = true;
        user.IsActive = true;
        user.UpdatedAt = DateTimeOffset.UtcNow;

        await _userRepo.UpdateAsync(user);

        return ResponseModel.Ok("Email verified.");
    }

    // ============================================================
    // LOGIN
    // ============================================================
    public async Task<ResponseModel<AuthResponse>> LoginAsync(
        LoginRequest request, string ipAddress, string userAgent)
    {
        var user = request.EmailOrUsername.Contains('@')
            ? await _userRepo.GetByEmailAsync(request.EmailOrUsername)
            : await _userRepo.GetByUsernameAsync(request.EmailOrUsername);

        if (user is null)
            throw new UnauthorizedException(ErrorMessages.InvalidCredentials);

        if (!user.EmailConfirmed)
            throw new UnauthorizedException(ErrorMessages.AccountNotVerified);

        if (!user.IsActive)
            throw new UnauthorizedException(ErrorMessages.AccountInactive);

        var result = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash!,
            request.Password);

        if (result == PasswordVerificationResult.Failed)
            throw new UnauthorizedException(ErrorMessages.InvalidCredentials);

        var roles = await _userRepo.GetRolesAsync(user.Id);

        var (accessToken, _) =
            _jwtService.GenerateAccessToken(user.Id, user.Email!, roles);

        var (rawRefresh, refreshHash, refreshExpiry, refreshJti) =
            _jwtService.GenerateRefreshToken();

        var refresh = RefreshToken.Create(
            user.Id,
            refreshHash,
            refreshExpiry,
            refreshJti,
            request.DeviceId,
            ipAddress,
            userAgent);

        await _refreshTokenRepo.AddAsync(refresh);

        return ResponseModel<AuthResponse>.Ok(new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = rawRefresh,
            ExpiresAt = DateTime.UtcNow.AddMinutes(15),
            User = _mapper.Map<UserInfoDto>(user)
        }, "Login successful.");
    }

    // ============================================================
    // REFRESH TOKEN
    // ============================================================
    public async Task<ResponseModel<AuthResponse>> RefreshTokenAsync(
        RefreshTokenRequest request, string ipAddress, string userAgent)
    {
        var hash = _jwtService.HashToken(request.RefreshToken);

        var stored = await _refreshTokenRepo.GetByTokenHashAsync(hash)
            ?? throw new UnauthorizedException(ErrorMessages.RefreshTokenInvalid);

        if (!stored.IsActive)
            throw new UnauthorizedException(ErrorMessages.RefreshTokenInvalid);

        var user = await _userRepo.GetByIdAsync(stored.UserId)
            ?? throw new UnauthorizedException(ErrorMessages.InvalidCredentials);

        await _refreshTokenRepo.RevokeAsync(stored.Id, "replaced");

        var roles = await _userRepo.GetRolesAsync(user.Id);

        var (accessToken, _) =
            _jwtService.GenerateAccessToken(user.Id, user.Email!, roles);

        var (rawRefresh, refreshHash, refreshExpiry, refreshJti) =
            _jwtService.GenerateRefreshToken();

        var newToken = RefreshToken.Create(
            user.Id,
            refreshHash,
            refreshExpiry,
            refreshJti,
            stored.DeviceId,
            ipAddress,
            userAgent);

        await _refreshTokenRepo.AddAsync(newToken);

        return ResponseModel<AuthResponse>.Ok(new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = rawRefresh,
            ExpiresAt = DateTime.UtcNow.AddMinutes(15),
            User = _mapper.Map<UserInfoDto>(user)
        }, "Token refreshed.");
    }

    // ============================================================
    // LOGOUT
    // ============================================================
    public async Task<ResponseModel> LogoutAsync(string refreshToken)
    {
        var hash = _jwtService.HashToken(refreshToken);
        var stored = await _refreshTokenRepo.GetByTokenHashAsync(hash);

        if (stored != null)
            await _refreshTokenRepo.RevokeAsync(stored.Id, "logout");

        return ResponseModel.Ok("Logged out successfully.");
    }
}