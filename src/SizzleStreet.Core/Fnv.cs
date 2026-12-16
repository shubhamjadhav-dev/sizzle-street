#nullable enable
using System.Text;

namespace SizzleStreet.Core
{
    /// <summary>FNV-1a: a short fingerprint of a text. Good for noticing accidents, not for security.</summary>
    internal static class Fnv
    {
        public static uint Hash32(string text)
        {
            var hash = 2166136261u;
            foreach (var b in Encoding.UTF8.GetBytes(text)) hash = unchecked((hash ^ b) * 16777619u);
            return hash;
        }

        public static ulong Hash64(string text)
        {
            var hash = 14695981039346656037ul;
            foreach (var b in Encoding.UTF8.GetBytes(text)) hash = unchecked((hash ^ b) * 1099511628211ul);
            return hash;
        }
    }
}
