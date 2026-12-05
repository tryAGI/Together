
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesCustomToolFormatVariant2Syntax
    {
        /// <summary>
        ///
        /// </summary>
        Lark,
        /// <summary>
        ///
        /// </summary>
        Regex,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesCustomToolFormatVariant2SyntaxExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesCustomToolFormatVariant2Syntax value)
        {
            return value switch
            {
                ResponsesCustomToolFormatVariant2Syntax.Lark => "lark",
                ResponsesCustomToolFormatVariant2Syntax.Regex => "regex",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesCustomToolFormatVariant2Syntax? ToEnum(string value)
        {
            return value switch
            {
                "lark" => ResponsesCustomToolFormatVariant2Syntax.Lark,
                "regex" => ResponsesCustomToolFormatVariant2Syntax.Regex,
                _ => null,
            };
        }
    }
}