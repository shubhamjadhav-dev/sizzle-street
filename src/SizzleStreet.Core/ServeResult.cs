#nullable enable
namespace SizzleStreet.Core
{
    public enum ServeError { None, LevelOver, UnknownCustomer, CustomerGone, AlreadyServed, NotFinished, NobodyWants }

    public readonly struct ServeResult
    {
        private ServeResult(ServeError error, int coins, Customer? customer)
        {
            Error = error;
            CoinsEarned = coins;
            Customer = customer;
        }

        public ServeError Error { get; }
        public int CoinsEarned { get; }

        /// <summary>Who received the food; null if the serve failed.</summary>
        public Customer? Customer { get; }
        public bool Success => Error == ServeError.None;

        public static ServeResult Ok(int coins, Customer customer) => new ServeResult(ServeError.None, coins, customer);
        public static ServeResult Fail(ServeError error) => new ServeResult(error, 0, null);
    }
}
