using LibraryProject.Core.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LibraryProject.API.Services
{
    public class JwtTokenService
    {
        private readonly IConfiguration configuration;

        public JwtTokenService(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        public string GenerateToken(LoginDto user)
        {
            var secret = configuration["Jwt:Secret"]
                ?? "MYTrainingJWTSecretKey2026Secure32Bytes!";
            var issuer   = configuration["Jwt:Issuer"]   ?? "LibraryProjectAPI";
            var audience = configuration["Jwt:Audience"] ?? "LibraryProjectClient";
            var expireMinutes = int.TryParse(configuration["Jwt:ExpireMinutes"], out var m) ? m : 1440;

            var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub,  user.LoginId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti,  Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Name,              user.Username),
                new Claim(ClaimTypes.Role,              user.RoleName),
                new Claim("roleId",   user.RoleId.ToString()),
                new Claim("roleName", user.RoleName),
            };

            if (user.MemberId.HasValue)
                claims.Add(new Claim("memberId", user.MemberId.Value.ToString()));

            var token = new JwtSecurityToken(
                issuer:             issuer,
                audience:           audience,
                claims:             claims,
                expires:            DateTime.UtcNow.AddMinutes(expireMinutes),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

