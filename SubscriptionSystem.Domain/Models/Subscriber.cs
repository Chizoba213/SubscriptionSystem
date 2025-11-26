namespace SubscriptionSystem.Domain.Models
{
    public class Subscriber
    {
        public int SubscriberId { get; set; }
        public int ServiceId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string PhoneNumber { get; set; }

        public Service Service { get; set; }
        public ICollection<Subscription> Subscriptions { get; set; }
    }
}
