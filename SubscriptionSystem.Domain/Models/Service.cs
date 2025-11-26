namespace SubscriptionSystem.Domain.Models
{
    public class Service
    {
        public int ServiceId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public ICollection<Subscriber> Subscribers { get; set; }
        public ICollection<Subscription> Subscriptions { get; set; }
    }
}
