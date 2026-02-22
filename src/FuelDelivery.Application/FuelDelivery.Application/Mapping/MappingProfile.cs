using FuelDelivery.Application.DTOs.Auth;
using FuelDelivery.Domain.Entities;

namespace FuelDelivery.Application.Mapping
{
    public class MappingProfile : AutoMapper.Profile

    {
        public MappingProfile()
        {
            // Domain -> DTO
            CreateMap<User, UserInfoDto>().ReverseMap();

            // RegisterRequest -> Domain
            CreateMap<RegisterRequest, User>().ReverseMap();

            // RefreshToken mapping
            CreateMap<RefreshToken, RefreshTokenRequest>().ReverseMap();

            // Otp mapping (if needed)
            CreateMap<OtpVerification, VerifyOtpRequest>().ReverseMap();
        }
    }
}
