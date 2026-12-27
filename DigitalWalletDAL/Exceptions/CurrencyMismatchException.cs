namespace DigitalWalletDAL.Exceptions;

public sealed class CurrencyMismatchException(string left, string right)
    : DigitalWalletException($"Currency mismatch: {left} and {right}");
