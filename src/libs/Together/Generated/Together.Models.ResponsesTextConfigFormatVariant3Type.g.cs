
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesTextConfigFormatVariant3Type
    {
        /// <summary>
        ///
        /// </summary>
        JsonSchema,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesTextConfigFormatVariant3TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesTextConfigFormatVariant3Type value)
        {
            return value switch
            {
                ResponsesTextConfigFormatVariant3Type.JsonSchema => "json_schema",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesTextConfigFormatVariant3Type? ToEnum(string value)
        {
            return value switch
            {
                "json_schema" => ResponsesTextConfigFormatVariant3Type.JsonSchema,
                _ => null,
            };
        }
    }
}