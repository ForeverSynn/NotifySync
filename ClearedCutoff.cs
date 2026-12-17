using System;
using System.Globalization;

namespace NotifySync
{
    /// <summary>
    /// The moment up to which a "clear list" hides a user's notifications. Kept free of Jellyfin
    /// types so the tests can run without a server.
    /// </summary>
    internal static class ClearedCutoff
    {
        /// <summary>
        /// The cutoff, in UTC ticks, for the date a client sent: now when it sent none or one
        /// that does not parse, and never later than now (a future date would hide every new
        /// title for good).
        /// </summary>
        /// <param name="date">The date the client sent, ISO 8601, or null.</param>
        /// <param name="utcNow">The current time, in UTC.</param>
        /// <returns>UTC ticks, compared against each notification's date in UTC.</returns>
        internal static long Ticks(string? date, DateTime utcNow)
        {
            // Any offset is converted, and a date without one is taken as UTC, so the value
            // always means what the comparison means. Read with RoundtripKind, a date with an
            // offset came back in the server's local time and was stored as if it were UTC, and
            // a date without one was clamped as local time but stored as UTC: on a server east
            // of UTC a date a little ahead got past the clamp.
            if (string.IsNullOrEmpty(date)
                || !DateTime.TryParse(date, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var parsed))
            {
                return utcNow.Ticks;
            }

            return parsed > utcNow ? utcNow.Ticks : parsed.Ticks;
        }
    }
}
