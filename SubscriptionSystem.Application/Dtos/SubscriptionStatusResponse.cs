namespace SubscriptionSystem.Application.Dtos;

public class SubscriptionStatusResponse
{
    public int ServiceId { get; set; }
    public int SubscriptionId { get; set; }
    public bool IsSubscribed { get; set; }
    public DateTime SubscribedAt { get; set; }
    public DateTime? UnSubscribedAt { get; set; }
}
