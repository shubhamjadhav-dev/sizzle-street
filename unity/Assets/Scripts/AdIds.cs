#if ADS_AND_SHOP // switched off for now, see D-015 in DECISIONS.md
#nullable enable
namespace SizzleStreet.Game
{
    /// <summary>
    /// Which AdMob app and ad the game uses. These are Google's public TEST ids: they show test ads and earn nothing.
    /// Replace them with the ids from your own AdMob account before publishing. Never tap real ads on your own phone:
    /// AdMob closes accounts for that. These ids are not secrets; they can be read from any published app.
    /// </summary>
    public static class AdIds
    {
        public const string AndroidApp = "ca-app-pub-3940256099942544~3347511713";
        public const string IosApp = "ca-app-pub-3940256099942544~1458002511";
        public const string AndroidRewarded = "ca-app-pub-3940256099942544/5224354917";
        public const string IosRewarded = "ca-app-pub-3940256099942544/1712485313";

        public static bool AreTestIds => AndroidRewarded.StartsWith("ca-app-pub-3940256099942544", System.StringComparison.Ordinal);
    }
}
#endif
