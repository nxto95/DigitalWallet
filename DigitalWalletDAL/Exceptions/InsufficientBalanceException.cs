namespace DigitalWalletDAL.Exceptions;

public sealed class InsufficientBalanceException(Guid walletId)
    : DigitalWalletException($"Wallet {walletId} has insufficient balance.");
