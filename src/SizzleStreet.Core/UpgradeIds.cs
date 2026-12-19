#nullable enable
namespace SizzleStreet.Core
{
    public static class UpgradeIds
    {
        public const string FasterStove = "faster-stove";
        public const string ComfyChairs = "comfy-chairs";
        public const string SturdyPans = "sturdy-pans";
        public const string FreshIngredients = "fresh-ingredients";

        /// <summary>The upgrade of one dish.</summary>
        public static string Recipe(string dishId) => "recipe-" + dishId;

        /// <summary>The upgrade of one kind of station.</summary>
        public static string Machine(string machine) => "machine-" + machine;

        // Elite upgrades, bought with diamonds
        public const string SmartStove = "smart-stove";
        public const string DoubleStove = "double-stove";
        public const string VipLounge = "vip-lounge";
        public const string GoldenPlates = "golden-plates";
    }
}
