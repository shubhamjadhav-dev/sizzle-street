#nullable enable
namespace SizzleStreet.Core
{
    public enum ServeError { None, LevelOver, UnknownCustomer, CustomerGone, AlreadyServed, WrongDish }

    public readonly struct ServeResult
    {
        private ServeResult(ServeError error, int coins)
        {
            Error = error;
            CoinsEarned = coins;
        }

        public ServeError Error { get; }
        public int CoinsEarned { get; }
        public bool Success => Error == ServeError.None;

        public static ServeResult Ok(int coins) => new ServeResult(ServeError.None, coins);
        public static ServeResult Fail(ServeError error) => new ServeResult(error, 0);
    }
}
