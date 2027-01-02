
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum BillingUsageLineItemDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Fixed,
        /// <summary>
        ///
        /// </summary>
        Usage,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BillingUsageLineItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BillingUsageLineItemDiscriminatorType value)
        {
            return value switch
            {
                BillingUsageLineItemDiscriminatorType.Fixed => "fixed",
                BillingUsageLineItemDiscriminatorType.Usage => "usage",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BillingUsageLineItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "fixed" => BillingUsageLineItemDiscriminatorType.Fixed,
                "usage" => BillingUsageLineItemDiscriminatorType.Usage,
                _ => null,
            };
        }
    }
}