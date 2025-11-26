namespace SubscriptionSystem.Application.DTO
{
    public class UnSubscribeResponse
    {
        public int SubscriptionId { get; set; }
        public int ServiceId { get; set; }
        public DateTime UnSubscribedAt { get; set; }

    }
}
