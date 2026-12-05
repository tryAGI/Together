
#nullable enable

namespace Together
{
    /// <summary>
    /// Optional output verbosity hint.
    /// </summary>
    public enum ResponsesTextConfigVerbosity
    {
        /// <summary>
        ///
        /// </summary>
        High,
        /// <summary>
        ///
        /// </summary>
        Low,
        /// <summary>
        ///
        /// </summary>
        Medium,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesTextConfigVerbosityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesTextConfigVerbosity value)
        {
            return value switch
            {
                ResponsesTextConfigVerbosity.High => "high",
                ResponsesTextConfigVerbosity.Low => "low",
                ResponsesTextConfigVerbosity.Medium => "medium",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesTextConfigVerbosity? ToEnum(string value)
        {
            return value switch
            {
                "high" => ResponsesTextConfigVerbosity.High,
                "low" => ResponsesTextConfigVerbosity.Low,
                "medium" => ResponsesTextConfigVerbosity.Medium,
                _ => null,
            };
        }
    }
}