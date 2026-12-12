
#nullable enable

namespace Together
{
    /// <summary>
    /// Metered spend.
    /// </summary>
    public enum UsageBillingLineItemType
    {
        /// <summary>
        ///
        /// </summary>
        Usage,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UsageBillingLineItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageBillingLineItemType value)
        {
            return value switch
            {
                UsageBillingLineItemType.Usage => "usage",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageBillingLineItemType? ToEnum(string value)
        {
            return value switch
            {
                "usage" => UsageBillingLineItemType.Usage,
                _ => null,
            };
        }
    }
}