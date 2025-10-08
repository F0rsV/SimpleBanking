namespace SimpleBanking.Core.Contracts
{
    public record CreateAccountRequest(string OwnerName, string AccountNumber, decimal InitialBalance, string Currency = "USD");
    public record DepositRequest(decimal Amount);
    public record WithdrawRequest(decimal Amount);
    public record TransferRequest(string FromAccountNumber, string ToAccountNumber, decimal Amount);
}
