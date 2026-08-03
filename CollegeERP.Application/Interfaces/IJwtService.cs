using CollegeERP.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CollegeERP.Application.Authentication.Interfaces;

public interface IJwtService
{
    Task<string> GenerateTokenAsync(JwtUserDto user);
}
