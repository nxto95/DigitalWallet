namespace DigitalWalletDAL.Exceptions;

public sealed class NonPositiveAmountException()
    : DigitalWalletException("The amount of an operation must be greater than zero.");
