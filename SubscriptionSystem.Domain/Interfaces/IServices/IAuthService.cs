using SubscriptionSystem.Application.Dtos;

namespace SubscriptionSystem.Domain.Interfaces.IServices;

public interface IAuthService
{
    Task<Result<string>> Authenticate(AuthRequest request);

}
