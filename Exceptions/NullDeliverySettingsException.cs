namespace EStore.Exceptions;

public class NullDeliverySettingsException : Exception
{
    public NullDeliverySettingsException() : base("Delivery Settings can't be null") 
    {
    }
}
