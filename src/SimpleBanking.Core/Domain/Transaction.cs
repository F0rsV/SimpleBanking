namespace SimpleBanking.Core.Domain
{
    public enum TransactionType { Deposit, Withdraw, TransferOut, TransferIn }

    public class Transaction
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid AccountId { get; set; }
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public Guid? RelatedAccountId { get; set; }
        public string? Description { get; set; }

        // Nav
        public Account Account { get; set; } = null!;
        public Account? RelatedAccount { get; set; }
    }
}
