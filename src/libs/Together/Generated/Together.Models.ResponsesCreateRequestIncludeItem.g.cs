
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesCreateRequestIncludeItem
    {
        /// <summary>
        ///
        /// </summary>
        ReasoningEncryptedContent,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesCreateRequestIncludeItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesCreateRequestIncludeItem value)
        {
            return value switch
            {
                ResponsesCreateRequestIncludeItem.ReasoningEncryptedContent => "reasoning.encrypted_content",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesCreateRequestIncludeItem? ToEnum(string value)
        {
            return value switch
            {
                "reasoning.encrypted_content" => ResponsesCreateRequestIncludeItem.ReasoningEncryptedContent,
                _ => null,
            };
        }
    }
}