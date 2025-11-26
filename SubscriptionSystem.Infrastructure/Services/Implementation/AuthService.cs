using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SubscriptionSystem.Application.Configuration;
using SubscriptionSystem.Application.Dtos;
using SubscriptionSystem.Domain.Interfaces.IServices;
using SubscriptionSystem.Domain.Models;
using SubscriptionSystem.Infrastructure.Persistence;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SubscriptionSystem.Infrastructure.Services.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly ILog _log;
        private readonly AppSettings _jwtSettings;
        private readonly AppDbContext _context;
        public AuthService(AppDbContext context, IOptions<AppSettings> jwtSettings, ILog log)
        {
            _context = context;
            _jwtSettings = jwtSettings.Value;
            _log = log;
        }

        public async Task<Result<string>> Authenticate(AuthRequest request)
        {
            try
            {
                _log.Write("Authenticate", $"Authentication attempt for ServiceId {request.ServiceId}");

                if (request == null)
                    return Result<string>.Fail("Invalid request");

                if (request.ServiceId <= 0)
                    return Result<string>.Fail("Invalid ServiceId");

                if (string.IsNullOrWhiteSpace(request.Password))
                    return Result<string>.Fail("Password is required");

                var subscriber = await _context.Subscribers
                    .FirstOrDefaultAsync(s => s.ServiceId == request.ServiceId);

                if (subscriber == null)
                {
                    _log.Write("Authenticate", $"Subscriber not found for ServiceId {request.ServiceId}");
                    return Result<string>.Fail("Subscriber not found");
                }

                if (string.IsNullOrWhiteSpace(subscriber.PasswordHash))
                {
                    _log.Write("Authenticate", $"Missing password hash for ServiceId {request.ServiceId}");
                    return Result<string>.Fail("Password not set for this subscriber");
                }

                bool passwordValid;
                try
                {
                    passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, subscriber.PasswordHash);
                }
                catch
                {
                    _log.Write("Authenticate", $"Invalid stored password hash format for ServiceId {request.ServiceId}");
                    return Result<string>.Fail("Invalid stored password format");
                }

                if (!passwordValid)
                {
                    _log.Write("Authenticate", $"Incorrect password for ServiceId {request.ServiceId}");
                    return Result<string>.Fail("Incorrect password");
                }

                var token = GenerateJwtToken(subscriber);
                if (string.IsNullOrWhiteSpace(token))
                {
                    _log.Write("Authenticate", $"Token generation failed for ServiceId {request.ServiceId}");
                    return Result<string>.Fail("Token generation failed");
                }

                _log.Write("Authenticate", $"Authentication successful for ServiceId {request.ServiceId}");
                return Result<string>.Ok(token);
            }
            catch (Exception ex)
            {
                _log.Write("Authenticate", $"Authentication error for ServiceId {request.ServiceId}: {ex.Message}");
                return Result<string>.Fail("Authentication failed due to an internal error");
            }
        }
        private string GenerateJwtToken(Subscriber subscriber)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSettings.AppJwt.Secret);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("SubscriberId", subscriber.SubscriberId.ToString()),
                    new Claim("ServiceId", subscriber.ServiceId.ToString()),
                    new Claim("PhoneNumber", subscriber.PhoneNumber)
                }),
                Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.AppJwt.ExpiryMinutes),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
