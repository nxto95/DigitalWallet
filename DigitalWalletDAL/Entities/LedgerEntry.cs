using DigitalWalletDAL.Enums;
using DigitalWalletDAL.ValueObjects;

namespace DigitalWalletDAL.Entities;

public class LedgerEntry
{
    public Guid Id { get; private set; }
    public Guid TransactionId { get; private set; }
    public Guid WalletId { get; private set; }
    public EntryDirection Direction { get; private set; }
    public Money Amount { get; private set; } = null!;

    private LedgerEntry() { } // for EF Core

    internal LedgerEntry(Guid transactionId, Guid walletId, EntryDirection direction, Money amount)
    {
        Id = Guid.NewGuid();
        TransactionId = transactionId;
        WalletId = walletId;
        Direction = direction;
        Amount = amount;
    }
}