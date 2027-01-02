
#nullable enable

namespace Together
{
    /// <summary>
    /// Context truncation strategy when input approaches the model context window.<br/>
    /// Default Value: disabled
    /// </summary>
    public enum ResponsesCreateRequestTruncation
    {
        /// <summary>
        ///
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        Disabled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesCreateRequestTruncationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesCreateRequestTruncation value)
        {
            return value switch
            {
                ResponsesCreateRequestTruncation.Auto => "auto",
                ResponsesCreateRequestTruncation.Disabled => "disabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesCreateRequestTruncation? ToEnum(string value)
        {
            return value switch
            {
                "auto" => ResponsesCreateRequestTruncation.Auto,
                "disabled" => ResponsesCreateRequestTruncation.Disabled,
                _ => null,
            };
        }
    }
}