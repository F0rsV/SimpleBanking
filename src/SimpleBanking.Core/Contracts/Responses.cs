using SimpleBanking.Core.Domain;

namespace SimpleBanking.Core.Contracts
{
    public record AccountResponse(string AccountNumber, string OwnerName, string Currency, decimal Balance, DateTime CreatedAt, DateTime UpdatedAt)
    {
        public static AccountResponse From(Account a) =>
            new(a.AccountNumber, a.OwnerName, a.Currency, a.Balance, a.CreatedAt, a.UpdatedAt);
    }

    public record TransactionResponse(string AccountNumber, string Type, decimal Amount, DateTime Timestamp, string? RelatedAccountNumber, string? Description)
    {
        public static TransactionResponse From(Transaction t) => new(
            t.Account.AccountNumber,
            t.Type.ToString(),
            t.Amount,
            t.Timestamp,
            t.RelatedAccount != null ? t.RelatedAccount.AccountNumber : null,
            t.Description
        );
    }
}
