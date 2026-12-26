
#nullable enable

namespace Together
{
    /// <summary>
    /// Kind of credit covering this line item.
    /// </summary>
    public enum FixedBillingLineItemAppliedCreditType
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
    public static class FixedBillingLineItemAppliedCreditTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FixedBillingLineItemAppliedCreditType value)
        {
            return value switch
            {
                FixedBillingLineItemAppliedCreditType.Credit => "CREDIT",
                FixedBillingLineItemAppliedCreditType.Postpaid => "POSTPAID",
                FixedBillingLineItemAppliedCreditType.Prepaid => "PREPAID",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FixedBillingLineItemAppliedCreditType? ToEnum(string value)
        {
            return value switch
            {
                "CREDIT" => FixedBillingLineItemAppliedCreditType.Credit,
                "POSTPAID" => FixedBillingLineItemAppliedCreditType.Postpaid,
                "PREPAID" => FixedBillingLineItemAppliedCreditType.Prepaid,
                _ => null,
            };
        }
    }
}