
#nullable enable

namespace Together
{
    /// <summary>
    /// Kind of credit covering this line item.
    /// </summary>
    public enum UsageBillingLineItemAppliedCreditType
    {
        /// <summary>
        ///
        /// </summary>
        Credit,
        /// <summary>
        ///
        /// </summary>
        Postpaid,
        /// <summary>
        ///
        /// </summary>
        Prepaid,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UsageBillingLineItemAppliedCreditTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageBillingLineItemAppliedCreditType value)
        {
            return value switch
            {
                UsageBillingLineItemAppliedCreditType.Credit => "CREDIT",
                UsageBillingLineItemAppliedCreditType.Postpaid => "POSTPAID",
                UsageBillingLineItemAppliedCreditType.Prepaid => "PREPAID",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageBillingLineItemAppliedCreditType? ToEnum(string value)
        {
            return value switch
            {
                "CREDIT" => UsageBillingLineItemAppliedCreditType.Credit,
                "POSTPAID" => UsageBillingLineItemAppliedCreditType.Postpaid,
                "PREPAID" => UsageBillingLineItemAppliedCreditType.Prepaid,
                _ => null,
            };
        }
    }
}