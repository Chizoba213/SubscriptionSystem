using SubscriptionSystem.Application.DTO;
using SubscriptionSystem.Application.Dtos;

namespace SubscriptionSystem.Domain.Interfaces.IServices;

public interface ISubscriptionsService
{
    Task<Result<SubscribeResponse>> Subscribe(SubscribeRequest request);
    Task<Result<UnSubscribeResponse>> UnSubscribe(UnSubscribeRequest request);
    Task<Result<SubscriptionStatusResponse>> CheckStatus(SubscribeRequest request);
}
