using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollegeERP.Application.Authentication.DTOs
{
    public class LoginResultDto
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public string? Token { get; set; }

        public string? Role { get; set; }

        public bool MustChangePassword { get; set; }
    }
}
