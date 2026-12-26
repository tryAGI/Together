
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesTextConfigFormatVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        JsonObject,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesTextConfigFormatVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesTextConfigFormatVariant2Type value)
        {
            return value switch
            {
                ResponsesTextConfigFormatVariant2Type.JsonObject => "json_object",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesTextConfigFormatVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "json_object" => ResponsesTextConfigFormatVariant2Type.JsonObject,
                _ => null,
            };
        }
    }
}