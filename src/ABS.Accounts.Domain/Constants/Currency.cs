using System.ComponentModel;

namespace ABS.Accounts.Domain.Constants
{
    public static class Currency
    {
        [Description("United States Dollar")]
        public const string USD = "USD";

        [Description("Euro")]
        public const string EUR = "EUR";

        [Description("British Pound Sterling")]
        public const string GBP = "GBP";

        [Description("Japanese Yen")]
        public const string JPY = "JPY";

        [Description("Canadian Dollar")]
        public const string CAD = "CAD";

        [Description("Australian Dollar")]
        public const string AUD = "AUD";

        [Description("Swiss Franc")]
        public const string CHF = "CHF";

        [Description("Chinese Yuan Renminbi")]
        public const string CNY = "CNY";

        [Description("Indian Rupee")]
        public const string INR = "INR";
    }
}
