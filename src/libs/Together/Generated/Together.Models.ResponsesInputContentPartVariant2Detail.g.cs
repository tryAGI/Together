
#nullable enable

namespace Together
{
    /// <summary>
    /// Optional image detail hint.
    /// </summary>
    public enum ResponsesInputContentPartVariant2Detail
    {
        /// <summary>
        ///
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        High,
        /// <summary>
        ///
        /// </summary>
        Low,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesInputContentPartVariant2DetailExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesInputContentPartVariant2Detail value)
        {
            return value switch
            {
                ResponsesInputContentPartVariant2Detail.Auto => "auto",
                ResponsesInputContentPartVariant2Detail.High => "high",
                ResponsesInputContentPartVariant2Detail.Low => "low",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesInputContentPartVariant2Detail? ToEnum(string value)
        {
            return value switch
            {
                "auto" => ResponsesInputContentPartVariant2Detail.Auto,
                "high" => ResponsesInputContentPartVariant2Detail.High,
                "low" => ResponsesInputContentPartVariant2Detail.Low,
                _ => null,
            };
        }
    }
}