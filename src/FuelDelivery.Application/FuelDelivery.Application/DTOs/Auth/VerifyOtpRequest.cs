using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuelDelivery.Application.DTOs.Auth
{
    public class VerifyOtpRequest
    {
        public string Email { get; set; } = default!;
        public string Otp { get; set; } = default!;
    }
}
