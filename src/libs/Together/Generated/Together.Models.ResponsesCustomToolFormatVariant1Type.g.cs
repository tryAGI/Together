
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesCustomToolFormatVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Text,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesCustomToolFormatVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesCustomToolFormatVariant1Type value)
        {
            return value switch
            {
                ResponsesCustomToolFormatVariant1Type.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesCustomToolFormatVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "text" => ResponsesCustomToolFormatVariant1Type.Text,
                _ => null,
            };
        }
    }
}