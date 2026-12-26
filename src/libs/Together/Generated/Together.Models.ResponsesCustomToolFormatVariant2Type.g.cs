
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesCustomToolFormatVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        Grammar,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesCustomToolFormatVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesCustomToolFormatVariant2Type value)
        {
            return value switch
            {
                ResponsesCustomToolFormatVariant2Type.Grammar => "grammar",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesCustomToolFormatVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "grammar" => ResponsesCustomToolFormatVariant2Type.Grammar,
                _ => null,
            };
        }
    }
}