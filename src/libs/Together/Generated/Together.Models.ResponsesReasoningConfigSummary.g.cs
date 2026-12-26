
#nullable enable

namespace Together
{
    /// <summary>
    /// Accepted for OpenAI SDK compatibility. Together returns full reasoning text in `reasoning.content` and leaves `reasoning.summary` empty.
    /// </summary>
    public enum ResponsesReasoningConfigSummary
    {
        /// <summary>
        ///
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        Concise,
        /// <summary>
        ///
        /// </summary>
        Detailed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesReasoningConfigSummaryExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesReasoningConfigSummary value)
        {
            return value switch
            {
                ResponsesReasoningConfigSummary.Auto => "auto",
                ResponsesReasoningConfigSummary.Concise => "concise",
                ResponsesReasoningConfigSummary.Detailed => "detailed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesReasoningConfigSummary? ToEnum(string value)
        {
            return value switch
            {
                "auto" => ResponsesReasoningConfigSummary.Auto,
                "concise" => ResponsesReasoningConfigSummary.Concise,
                "detailed" => ResponsesReasoningConfigSummary.Detailed,
                _ => null,
            };
        }
    }
}