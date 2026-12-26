using System;
using System.Collections.Generic;
using System.Text;
using global::RMS.Application.DTOs.Auth;
using RMS.Application.DTOs.Auth;
namespace RMS.Application.Interfaces
{


    namespace RMS.Application.Interfaces
    {
        public interface IAuthService
        {
            Task<AuthResponse> RegisterAsync(RegisterRequest request);

            Task<AuthResponse> LoginAsync(LoginRequest request);
        }
    }
}
