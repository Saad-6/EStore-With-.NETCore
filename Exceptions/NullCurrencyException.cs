namespace EStore.Exceptions;

public class NullCurrencyException : Exception
{
    public NullCurrencyException() : base("Currency can't be null")
    {
    
    }
}
