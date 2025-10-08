using SimpleBanking.Core.Domain;

namespace SimpleBanking.Core.Contracts
{
    public record AccountResponse(string AccountNumber, string OwnerName, string Currency, decimal Balance, DateTime CreatedAt, DateTime UpdatedAt)
    {
        public static AccountResponse From(Account a) =>
            new(a.AccountNumber, a.OwnerName, a.Currency, a.Balance, a.CreatedAt, a.UpdatedAt);
    }
}
