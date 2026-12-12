
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesTextConfigFormatVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Text,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesTextConfigFormatVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesTextConfigFormatVariant1Type value)
        {
            return value switch
            {
                ResponsesTextConfigFormatVariant1Type.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesTextConfigFormatVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "text" => ResponsesTextConfigFormatVariant1Type.Text,
                _ => null,
            };
        }
    }
}