using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DomainServices.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace DomainServices.Services
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GerarToken(Guid contaCorrenteId)
        {
            var chave = _configuration["Jwt:Key"];
            var emissor = _configuration["Jwt:Issuer"];
            var audiencia = _configuration["Jwt:Audience"];
            var duracaoMin = int.Parse(_configuration["Jwt:ExpiresInMinutes"] ?? "30");

            var claims = new[]
            {
                new Claim("ContaId", contaCorrenteId.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chave));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: emissor,
                audience: audiencia,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(duracaoMin),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}