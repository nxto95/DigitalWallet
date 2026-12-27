using DigitalWalletDAL.Exceptions;
using DigitalWalletDAL.ValueObjects;

namespace DigitalWalletDAL.Entities;

public class Wallet
{
    public Guid Id { get; private set; }
    public string UserId { get; private set; } = null!;
    public Money Balance { get; private set; } = null!;
    public DateTime CreatedAtUtc { get; private set; }

    private Wallet() { } // for EF Core

    public Wallet(string userId, string currency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        Id = Guid.NewGuid();
        UserId = userId;
        Balance = Money.Zero(currency);
        CreatedAtUtc = DateTime.UtcNow;
    }

    // internal: from other projects, money moves only through Transaction
    internal void Deposit(Money amount)
    {
        EnsurePositive(amount);
        Balance = Balance.Add(amount);
    }

    internal void Withdraw(Money amount)
    {
        EnsurePositive(amount);
        Balance.EnsureSameCurrency(amount);

        if (amount.Amount > Balance.Amount)
            throw new InsufficientBalanceException(Id);

        Balance = Balance.Subtract(amount);
    }

    private static void EnsurePositive(Money amount)
    {
        if (amount.Amount <= 0)
            throw new NonPositiveAmountException();
    }
}