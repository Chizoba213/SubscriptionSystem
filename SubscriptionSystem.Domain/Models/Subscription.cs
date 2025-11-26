namespace SubscriptionSystem.Domain.Models;

public class Subscription
{
    public int SubscriptionId { get; set; }
    public int SubscriberId { get; set; }
    public int ServiceId { get; set; }
    public string PhoneNumber { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; }
    public Subscriber Subscriber { get; set; }
    public Service Service { get; set; }
}
