namespace DigitalWalletDAL.Exceptions;

public sealed class SameWalletTransferException()
    : DigitalWalletException("Cannot transfer to the same wallet.");
