using DigitalWalletDAL.Enums;
using DigitalWalletDAL.Exceptions;
using DigitalWalletDAL.ValueObjects;

namespace DigitalWalletDAL.Entities;

public class Transaction
{
    private readonly List<LedgerEntry> _entries = [];

    public Guid Id { get; private set; }
    public TransactionType Type { get; private set; }
    public string IdempotencyKey { get; private set; } = null!;
    public DateTime CreatedAtUtc { get; private set; }
    public IReadOnlyCollection<LedgerEntry> Entries => _entries.AsReadOnly();

    private Transaction() { } // for EF Core

    private Transaction(TransactionType type, string idempotencyKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(idempotencyKey);

        Id = Guid.NewGuid();
        Type = type;
        IdempotencyKey = idempotencyKey;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public static Transaction Deposit(Wallet wallet, Money amount, string idempotencyKey)
    {
        var transaction = new Transaction(TransactionType.Deposit, idempotencyKey);
        wallet.Deposit(amount);
        transaction.AddEntry(wallet, EntryDirection.Credit, amount);
        return transaction;
    }

    public static Transaction Withdrawal(Wallet wallet, Money amount, string idempotencyKey)
    {
        var transaction = new Transaction(TransactionType.Withdrawal, idempotencyKey);
        wallet.Withdraw(amount);
        transaction.AddEntry(wallet, EntryDirection.Debit, amount);
        return transaction;
    }

    public static Transaction Transfer(Wallet from, Wallet to, Money amount, string idempotencyKey)
    {
        if (from.Id == to.Id)
            throw new SameWalletTransferException();

        // check the receiver before changing the sender
        to.Balance.EnsureSameCurrency(amount);

        var transaction = new Transaction(TransactionType.Transfer, idempotencyKey);
        from.Withdraw(amount);
        to.Deposit(amount);
        transaction.AddEntry(from, EntryDirection.Debit, amount);
        transaction.AddEntry(to, EntryDirection.Credit, amount);
        return transaction;
    }

    private void AddEntry(Wallet wallet, EntryDirection direction, Money amount) =>
        _entries.Add(new LedgerEntry(Id, wallet.Id, direction, amount));
}