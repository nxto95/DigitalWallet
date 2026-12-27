
namespace DigitalWalletDAL.Exceptions
{
    public class InvalidAmountException(decimal amount) : DigitalWalletException($"Amount must be zero or more, with at most 2 decimal places. Got: {amount}")
    {

    }
}