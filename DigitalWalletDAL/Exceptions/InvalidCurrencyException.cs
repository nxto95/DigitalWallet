
namespace DigitalWalletDAL.Exceptions
{
    public class InvalidCurrencyException(string currency) : DigitalWalletException($"Currency must be a 3-letter code. Got: '{currency}'")
    {

    }
}