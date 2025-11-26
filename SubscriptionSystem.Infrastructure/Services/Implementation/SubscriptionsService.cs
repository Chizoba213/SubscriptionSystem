using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SubscriptionSystem.Application.DTO;
using SubscriptionSystem.Application.Dtos;
using SubscriptionSystem.Domain.Constants;
using SubscriptionSystem.Domain.Interfaces.IServices;
using SubscriptionSystem.Domain.Models;
using SubscriptionSystem.Infrastructure.Persistence;

namespace SubscriptionSystem.Infrastructure.Services.Implementation;

public class SubscriptionsService : ISubscriptionsService
{
    private readonly ILogger<SubscriptionsService> _logger;
    private readonly ILog _log;
    private readonly AppDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public SubscriptionsService(ILogger<SubscriptionsService> logger, ILog log, AppDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _logger = logger;
        _log = log;
        _httpContextAccessor = httpContextAccessor;
    }
    public async Task<Result<SubscribeResponse>> Subscribe(SubscribeRequest request)
    {
        try
        {
            _log.Write("Subscribe", $"Starting subscribe request for ServiceId={request.ServiceId}, Phone={request.PhoneNumber}");

            var service = await _context.Services.FindAsync(request.ServiceId);
            if (service == null || !service.IsActive)
            {
                _log.Write("Subscribe", $"Failed: Service {request.ServiceId} not found or inactive");
                return Result<SubscribeResponse>.Fail("Service not found or inactive");
            }

            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null)
            {
                _log.Write("Subscribe", "Failed: No HttpContext User");
                return Result<SubscribeResponse>.Fail("Subscriber not authenticated");
            }

            var subscriberClaim = user.FindFirst("SubscriberId");
            var serviceIdClaim = user.FindFirst("ServiceId")?.Value;
            var phoneNumberClaim = user.FindFirst("PhoneNumber")?.Value;

            if (subscriberClaim == null)
            {
                _log.Write("Subscribe", "Failed: SubscriberId not found");
                return Result<SubscribeResponse>.Fail("Subscriber not found");
            }

            if (serviceIdClaim != request.ServiceId.ToString())
            {
                _log.Write("Subscribe", $"Failed: Service mismatch. Token service = {serviceIdClaim}, Request service = {request.ServiceId}");
                return Result<SubscribeResponse>.Fail($"You can only subscribe to service {serviceIdClaim} here");
            }

            if (string.IsNullOrWhiteSpace(phoneNumberClaim) || string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                _log.Write("Subscribe", "Failed: Phone number missing in token or request");
                return Result<SubscribeResponse>.Fail("Phone number missing");
            }

            var normalizedClaim = phoneNumberClaim.Trim();
            var normalizedRequest = request.PhoneNumber.Trim();

            if (!string.Equals(normalizedClaim, normalizedRequest, StringComparison.OrdinalIgnoreCase))
            {
                _log.Write("Subscribe", $"Failed: Phone mismatch. Claim = {normalizedClaim}, Request = {normalizedRequest}");
                return Result<SubscribeResponse>.Fail("Incorrect Phone number");
            }

            var subscriberId = int.Parse(subscriberClaim.Value);

            _log.Write("Subscribe", $"Checking existing subscription for Subscriber={subscriberId}, Service={request.ServiceId}, Phone={normalizedRequest}");

            var existingSubscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.SubscriberId == subscriberId
                                       && s.ServiceId == request.ServiceId
                                       && s.PhoneNumber == normalizedRequest);

            if (existingSubscription != null)
            {
                if (existingSubscription.EndDate == null || existingSubscription.EndDate > DateTime.UtcNow)
                {
                    _log.Write("Subscribe", $"Failed: Subscriber {subscriberId} already subscribed to Service {request.ServiceId}");
                    return Result<SubscribeResponse>.Fail("You are already subscribed to this service");
                }

                var newSubscription = new Subscription
                {
                    SubscriberId = subscriberId,
                    ServiceId = request.ServiceId,
                    PhoneNumber = normalizedRequest,
                    StartDate = DateTime.UtcNow,
                    Status = SubscriptionStatus.Active
                };

                _context.Subscriptions.Add(newSubscription);
                await _context.SaveChangesAsync();

                _log.Write("Subscribe", $"Subscriber {subscriberId} re-subscribed to Service {request.ServiceId}");

                return Result<SubscribeResponse>.Ok(new SubscribeResponse
                {
                    SubscriptionId = newSubscription.SubscriptionId
                });
            }

            var subscription = new Subscription
            {
                SubscriberId = subscriberId,
                ServiceId = request.ServiceId,
                PhoneNumber = normalizedRequest,
                StartDate = DateTime.UtcNow,
                Status = SubscriptionStatus.Active
            };

            _context.Subscriptions.Add(subscription);
            await _context.SaveChangesAsync();

            _log.Write("Subscribe", $"Subscriber {subscriberId} successfully subscribed to Service {request.ServiceId}");

            return Result<SubscribeResponse>.Ok(new SubscribeResponse
            {
                SubscriptionId = subscription.SubscriptionId
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Subscribe error");
            _log.Write("Subscribe-Exception", $"Error: {ex.Message}");

            return Result<SubscribeResponse>.Fail("An error occurred while processing your subscription");
        }
    }

    public async Task<Result<UnSubscribeResponse>> UnSubscribe(UnSubscribeRequest request)
    {
        try
        {
            _log.Write("UnSubscribe", "Starting unsubscribe request");

            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null)
            {
                _log.Write("UnSubscribe", "Failed: No HttpContext User");
                return Result<UnSubscribeResponse>.Fail("No user context available");
            }

            var subscriberClaim = user.FindFirst("SubscriberId");
            if (subscriberClaim == null)
            {
                _log.Write("UnSubscribe", "Failed: SubscriberId not found");
                return Result<UnSubscribeResponse>.Fail("SubscriberId not found");
            }

            var serviceIdClaim = user.FindFirst("ServiceId")?.Value;
            if (serviceIdClaim != request.ServiceId.ToString())
            {
                _log.Write("UnSubscribe", $"Failed: Service mismatch. Token service = {serviceIdClaim}, Request service = {request.ServiceId}");
                return Result<UnSubscribeResponse>.Fail($"You can only unsubscribe from service {serviceIdClaim} here");
            }

            var phoneNumberClaim = user.FindFirst("PhoneNumber")?.Value;
            if (string.IsNullOrWhiteSpace(phoneNumberClaim) || string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                _log.Write("UnSubscribe", "Failed: Phone number missing");
                return Result<UnSubscribeResponse>.Fail("Phone number missing");
            }

            var normalizedClaim = phoneNumberClaim.Trim();
            var normalizedRequest = request.PhoneNumber.Trim();

            if (!string.Equals(normalizedClaim, normalizedRequest, StringComparison.OrdinalIgnoreCase))
            {
                _log.Write("UnSubscribe", $"Failed: Phone mismatch. Claim = {normalizedClaim}, Request = {normalizedRequest}");
                return Result<UnSubscribeResponse>.Fail("Incorrect Phone number");
            }

            var subscriberId = int.Parse(subscriberClaim.Value);

            _log.Write("UnSubscribe", $"Checking existing subscription for Subscriber {subscriberId}, Service {request.ServiceId}");

            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.SubscriberId == subscriberId && s.ServiceId == request.ServiceId && s.Status == SubscriptionStatus.Active);

            if (subscription == null)
            {
                _log.Write("UnSubscribe", $"No active subscription for Subscriber {subscriberId}, Service {request.ServiceId}");
                return Result<UnSubscribeResponse>.Fail("Subscription not found");
            }

            subscription.Status = SubscriptionStatus.Inactive;
            subscription.EndDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _log.Write("UnSubscribe", $"Subscriber {subscriberId} successfully unsubscribed from Service {request.ServiceId}");

            var response = new UnSubscribeResponse
            {
                SubscriptionId = subscription.SubscriptionId,
                ServiceId = subscription.ServiceId,
                UnSubscribedAt = DateTime.UtcNow,
                
            };

            return Result<UnSubscribeResponse>.Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while unsubscribing service");
            _log.Write("UnSubscribe-Exception", $"Error: {ex.Message}");

            return Result<UnSubscribeResponse>.Fail("Error processing unsubscribe request");
        }
    }

    public async Task<Result<SubscriptionStatusResponse>> CheckStatus(SubscribeRequest request)
    {
        try
        {
            _log.Write("CheckStatus", "Starting subscription status check");

            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null)
            {
                _log.Write("CheckStatus", "Failed: No HttpContext User");
                return Result<SubscriptionStatusResponse>.Fail("No user context available");
            }

            var subscriberClaim = user.FindFirst("SubscriberId");
            if (subscriberClaim == null)
            {
                _log.Write("CheckStatus", "Failed: SubscriberId claim missing");
                return Result<SubscriptionStatusResponse>.Fail("SubscriberId not found");
            }

            var subscriberId = int.Parse(subscriberClaim.Value);

            var serviceIdClaim = user.FindFirst("ServiceId")?.Value;
            if (serviceIdClaim != request.ServiceId.ToString())
            {
                _log.Write("CheckStatus", $"Failed: Service mismatch. Token service = {serviceIdClaim}, Request service = {request.ServiceId}");
                return Result<SubscriptionStatusResponse>.Fail($"You can only check status for service {serviceIdClaim} here");
            }

            var phoneNumberClaim = user.FindFirst("PhoneNumber")?.Value;
            if (string.IsNullOrWhiteSpace(phoneNumberClaim) || string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                _log.Write("CheckStatus", "Failed: Phone number claim or request phone missing");
                return Result<SubscriptionStatusResponse>.Fail("Phone number missing");
            }

            var normalizedClaim = phoneNumberClaim.Trim();
            var normalizedRequest = request.PhoneNumber.Trim();

            if (!string.Equals(normalizedClaim, normalizedRequest, StringComparison.OrdinalIgnoreCase))
            {
                _log.Write("CheckStatus", $"Failed: Phone mismatch. Claim = {normalizedClaim}, Request = {normalizedRequest}");
                return Result<SubscriptionStatusResponse>.Fail("Incorrect Phone number");
            }

            _log.Write("CheckStatus", $"Checking subscription for SubscriberId={subscriberId}, ServiceId={request.ServiceId}");

            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.SubscriberId == subscriberId && s.ServiceId == request.ServiceId);

            if (subscription == null)
            {
                _log.Write("CheckStatus", $"No subscription found for Subscriber {subscriberId}");
                return Result<SubscriptionStatusResponse>.Ok(new SubscriptionStatusResponse
                {
                    ServiceId = request.ServiceId,
                    IsSubscribed = false
                });
            }

            if (subscription.Status == SubscriptionStatus.Active)
            {
                _log.Write("CheckStatus", $"Active subscription found for Subscriber {subscriberId}");
                return Result<SubscriptionStatusResponse>.Ok(new SubscriptionStatusResponse
                {
                    ServiceId = request.ServiceId,
                    IsSubscribed = true,
                    SubscriptionId = subscription.SubscriptionId,
                    SubscribedAt = subscription.StartDate
                });
            }
            else
            {
                _log.Write("CheckStatus", $"Subscription ended for Subscriber {subscriberId}");
                return Result<SubscriptionStatusResponse>.Ok(new SubscriptionStatusResponse
                {
                    ServiceId = request.ServiceId,
                    IsSubscribed = false,
                    SubscriptionId = subscription.SubscriptionId,
                    SubscribedAt = subscription.StartDate,
                    UnSubscribedAt = subscription.EndDate
                });
            }
        }
        catch (Exception ex)
        {
            _log.Write("CheckStatus-Exception", $"Message: {ex.Message}");
            return Result<SubscriptionStatusResponse>.Fail("Error checking subscription status");
        }
    }
}
