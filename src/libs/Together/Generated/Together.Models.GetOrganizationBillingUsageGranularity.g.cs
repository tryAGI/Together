
#nullable enable

namespace Together
{
    /// <summary>
    /// Time window size for rows. 'hour' returns ~24x more rows than 'day'.<br/>
    /// Default Value: day
    /// </summary>
    public enum GetOrganizationBillingUsageGranularity
    {
        /// <summary>
        ///
        /// </summary>
        Day,
        /// <summary>
        ///
        /// </summary>
        Hour,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetOrganizationBillingUsageGranularityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetOrganizationBillingUsageGranularity value)
        {
            return value switch
            {
                GetOrganizationBillingUsageGranularity.Day => "day",
                GetOrganizationBillingUsageGranularity.Hour => "hour",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetOrganizationBillingUsageGranularity? ToEnum(string value)
        {
            return value switch
            {
                "day" => GetOrganizationBillingUsageGranularity.Day,
                "hour" => GetOrganizationBillingUsageGranularity.Hour,
                _ => null,
            };
        }
    }
}