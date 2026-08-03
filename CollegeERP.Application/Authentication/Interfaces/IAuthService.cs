using CollegeERP.Application.Authentication.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollegeERP.Application.Authentication.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResultDto> LoginAsync(LoginDto request);

        Task ChangePasswordAsync(ChangePasswordDto request);

        Task ForgotPasswordAsync(ForgotPasswordDto request);

        Task<VerifyOtpResultDto> VerifyOtpAsync(VerifyOtpDto request);

        Task ResetPasswordAsync(ResetPasswordDto request);
    }
}
