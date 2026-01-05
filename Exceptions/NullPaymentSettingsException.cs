namespace EStore.Exceptions
{
    public class NullPaymentSettingsException  : Exception
    {
        public NullPaymentSettingsException() : base("Payment settings cannot be null")
        {
        }
    }
}
