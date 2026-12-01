using System;
using System.Globalization;

namespace EliteAuctions
{
    public static class Money
    {
        private static readonly CultureInfo IndianCulture = new CultureInfo("en-IN");

        /// <summary>
        /// Formats an amount in Indian Rupees with full lakh/crore digit grouping (e.g., ₹4,20,000 or ₹5,00,00,000).
        /// </summary>
        public static string Format(decimal amount)
        {
            return "₹" + amount.ToString("#,##,##,##0", IndianCulture);
        }

        public static string Format(object amountObj)
        {
            if (amountObj == null || amountObj == DBNull.Value)
            {
                return "₹0";
            }

            return Format(Convert.ToDecimal(amountObj, CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Formats large numbers compactly in Lakhs (L) or Crores (Cr) (e.g. ₹4.20 Cr or ₹42.00 L).
        /// </summary>
        public static string FormatCompact(decimal amount)
        {
            decimal abs = Math.Abs(amount);
            if (abs >= 10000000m) // 1 Crore = 10,000,000
            {
                return "₹" + (amount / 10000000m).ToString("0.##", CultureInfo.InvariantCulture) + " Cr";
            }
            if (abs >= 100000m) // 1 Lakh = 100,000
            {
                return "₹" + (amount / 100000m).ToString("0.##", CultureInfo.InvariantCulture) + " L";
            }
            return Format(amount);
        }
    }
}
