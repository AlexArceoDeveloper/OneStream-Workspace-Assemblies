using System;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    // OneStream substitutes the namespace tokens. The same source builds outside the platform.
    public static class ReportingCore
    {
        public static string FlashTitle(string period) => "Operating flash | " + ValidPeriod(period);

        public static string AccountScope(string group)
        {
            // Return fixed expressions, never concatenate user-supplied member scripts.
            return group?.Trim().ToUpperInvariant() switch
            {
                "SALES" => "A#Revenue",
                "COSTS" => "A#OperatingExpenses",
                "BOTH" => "A#Revenue,A#OperatingExpenses",
                _ => throw new ArgumentException("Expected Sales, Costs or Both.", nameof(group))
            };
        }

        public static DataTable Variance(decimal revenue, decimal revenueBudget,
            decimal operatingExpenses, decimal expenseBudget)
        {
            var result = new DataTable("FlashVariance") { Locale = CultureInfo.InvariantCulture };
            result.Columns.Add("Metric", typeof(string));
            result.Columns.Add("Actual", typeof(decimal));
            result.Columns.Add("Budget", typeof(decimal));
            result.Columns.Add("Variance", typeof(decimal));
            result.Columns.Add("VariancePct", typeof(decimal));
            result.Columns.Add("Favorable", typeof(bool));

            void Add(string name, decimal actual, decimal budget, bool lowerIsBetter)
            {
                decimal diff = actual - budget;
                object pct = budget == 0m ? DBNull.Value : diff / Math.Abs(budget);
                result.Rows.Add(name, actual, budget, diff, pct, lowerIsBetter ? diff <= 0 : diff >= 0);
            }

            Add("Revenue", revenue, revenueBudget, false);
            Add("OperatingExpenses", operatingExpenses, expenseBudget, true);
            Add("OperatingResult", revenue - operatingExpenses, revenueBudget - expenseBudget, false);
            return result;
        }

        public static DataTable DemoVariance(string period)
        {
            int month = DemoMonth(period);
            return DemoVarianceForRange(month, month, "FlashVariance");
        }

        public static DataTable DemoVarianceYTD(string throughPeriod)
        {
            return DemoVarianceForRange(1, DemoMonth(throughPeriod), "FlashVarianceYTD");
        }

        private static DataTable DemoVarianceForRange(int start, int end, string tableName)
        {
            // Aggregate the inputs, not the monthly percentages or favorability flags.
            decimal sales = 0m, salesPlan = 0m, costs = 0m, costPlan = 0m;
            // Fictional monthly amounts, EUR. Deliberately include favorable and adverse periods.
            for (int month = start; month <= end; month++)
            {
                decimal plannedSales = 100000m + month * 4000m;
                decimal plannedCosts = 66000m + month * 1500m;
                salesPlan += plannedSales;
                costPlan += plannedCosts;
                sales += plannedSales + (month % 2 == 0 ? -3200m : 8500m);
                costs += plannedCosts + (month % 3 == 0 ? 2400m : -1100m);
            }
            var table = Variance(sales, salesPlan, costs, costPlan);
            table.TableName = tableName;
            return table;
        }

        public static DataTable DemoTrend(string throughPeriod)
        {
            int end = DemoMonth(throughPeriod);
            var trend = new DataTable("FlashTrend") { Locale = CultureInfo.InvariantCulture };
            trend.Columns.Add("Period", typeof(string));
            trend.Columns.Add("Actual", typeof(decimal));
            trend.Columns.Add("Budget", typeof(decimal));
            trend.Columns.Add("CumulativeVariance", typeof(decimal));
            decimal cumulative = 0m;
            for (int i = 1; i <= end; i++)
            {
                string key = FormattableString.Invariant($"2026M{i}");
                using DataTable snapshot = DemoVariance(key);
                DataRow result = snapshot.Rows[2];
                cumulative += (decimal)result["Variance"];
                trend.Rows.Add(key, result["Actual"], result["Budget"], cumulative);
            }
            return trend;
        }

        private static string ValidPeriod(string period)
        {
            if (period == null || !Regex.IsMatch(period, @"\A[1-9][0-9]{3}M(?:[1-9]|1[0-2])\z",
                RegexOptions.CultureInvariant | RegexOptions.NonBacktracking))
                throw new ArgumentException("Expected a monthly period such as 2026M3.", nameof(period));
            return period;
        }

        private static int DemoMonth(string period)
        {
            if (!ValidPeriod(period).StartsWith("2026M", StringComparison.Ordinal))
                throw new ArgumentOutOfRangeException(nameof(period), "The sample only covers 2026.");
            return int.Parse(period.Substring(5), CultureInfo.InvariantCulture);
        }
    }
}
