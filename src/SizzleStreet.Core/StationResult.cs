#nullable enable
namespace SizzleStreet.Core
{
    public readonly struct StationResult
    {
        private StationResult(StationError error, string? item)
        {
            Error = error;
            Item = item;
        }

        public StationError Error { get; }
        public string? Item { get; }
        public bool Success => Error == StationError.None;

        public static StationResult Ok(string? item = null) => new StationResult(StationError.None, item);
        public static StationResult Fail(StationError error) => new StationResult(error, null);
    }
}
