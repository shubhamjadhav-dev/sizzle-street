#nullable enable
namespace SizzleStreet.Core
{
    public enum PurchaseError { None, UnknownUpgrade, MaxLevelReached, InsufficientCoins, InsufficientDiamonds, Locked }

    public readonly struct PurchaseResult
    {
        private PurchaseResult(PurchaseError error, int newLevel)
        {
            Error = error;
            NewLevel = newLevel;
        }

        public PurchaseError Error { get; }
        public int NewLevel { get; }
        public bool Success => Error == PurchaseError.None;

        public static PurchaseResult Ok(int newLevel) => new PurchaseResult(PurchaseError.None, newLevel);
        public static PurchaseResult Fail(PurchaseError error) => new PurchaseResult(error, 0);
    }
}
