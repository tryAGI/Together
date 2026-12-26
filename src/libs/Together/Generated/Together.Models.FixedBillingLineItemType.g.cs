
#nullable enable

namespace Together
{
    /// <summary>
    /// A fixed commitment charge, such as a reservation.
    /// </summary>
    public enum FixedBillingLineItemType
    {
        /// <summary>
        ///
        /// </summary>
        Fixed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FixedBillingLineItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FixedBillingLineItemType value)
        {
            return value switch
            {
                FixedBillingLineItemType.Fixed => "fixed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FixedBillingLineItemType? ToEnum(string value)
        {
            return value switch
            {
                "fixed" => FixedBillingLineItemType.Fixed,
                _ => null,
            };
        }
    }
}