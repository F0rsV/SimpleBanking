namespace SimpleBanking.Core.Domain
{
    public class Account
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string AccountNumber { get; set; }
        public required string OwnerName { get; set; }
        public string Currency { get; set; } = "USD";
        public decimal Balance { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
