using System;

namespace UMVC_Canteen_InventorySystem.Services
{
    internal static class StockThresholdPolicy
    {
        internal const int HistoryDays = 30;
        internal const int BusinessUtcOffsetHours = 8;
        internal const int MinimumStockedDays = 7;
        internal const int FallbackUnits = 5;
        internal const int LeadTimeDays = 2;
        internal const int BufferDays = 1;

        // Sales and stock movements use UTC. The canteen's reporting day starts at midnight in Manila.
        internal static DateTime GetWindowEndUtc(DateTime utcNow) =>
            utcNow.AddHours(BusinessUtcOffsetHours).Date.AddHours(-BusinessUtcOffsetHours);

        internal static int Calculate(decimal netUnitsSold, int stockedDays)
        {
            if (stockedDays < MinimumStockedDays) return FallbackUnits;
            decimal level = Math.Ceiling(netUnitsSold * (LeadTimeDays + BufferDays) / stockedDays);
            return (int)Math.Min(int.MaxValue, level);
        }
    }
}
