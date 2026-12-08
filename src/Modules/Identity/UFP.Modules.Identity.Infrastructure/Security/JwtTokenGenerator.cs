using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using UFP.Modules.Identity.Infrastructure.Identity;
using UFP.Modules.Identity.Application.Interfaces;

namespace UFP.Modules.Identity.Infrastructure.Security
{
    public sealed class JwtTokenGenerator : IJwtTokenGenerator
    {
        //---------Jwt DI ----------------------------------------------------------------------    
        private readonly JwtOptions _jwtOptions;

        //---------Constructor ----------------------------------------------------------------------
        public JwtTokenGenerator(IOptions<JwtOptions> jwtOptions)
        {
            _jwtOptions = jwtOptions.Value;
        }

        //---------Interface GenerateToken method ----------------------------------------------------------------------
        public (string AccessToken, DateTimeOffset ExpiresAtUtc) GenerateToken(
            ApplicationUser user,
            IEnumerable<string> roles)
        {
            var claims = new List<Claim>
        {
            new(
                ClaimTypes.NameIdentifier,
                user.Id.ToString()),

            new(
                ClaimTypes.Email,
                user.Email ?? string.Empty),

            new(
                ClaimTypes.Name,
                user.DisplayName),

            new Claim(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()),

            new Claim(
                JwtRegisteredClaimNames.Sub,
                user.Id.ToString())
        };
            claims.AddRange(
                roles.Select(
                    role => new Claim(
                        ClaimTypes.Role,
                        role)));

            var key =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        _jwtOptions.SecretKey));

            var credentials =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

            var expiresAtUtc = DateTimeOffset.FromUnixTimeSeconds(
                DateTimeOffset.UtcNow
                    .AddMinutes(_jwtOptions.ExpirationMinutes)
                    .ToUnixTimeSeconds());




            var token =
                new JwtSecurityToken(
                    issuer: _jwtOptions.Issuer,
                    audience: _jwtOptions.Audience,
                    claims: claims,
                    expires: expiresAtUtc.UtcDateTime,
                    signingCredentials: credentials);

            return (
                new JwtSecurityTokenHandler().WriteToken(token),
                expiresAtUtc);
        }
    }
}