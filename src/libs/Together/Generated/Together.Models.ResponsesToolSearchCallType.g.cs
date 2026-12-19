
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesToolSearchCallType
    {
        /// <summary>
        ///
        /// </summary>
        ToolSearchCall,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesToolSearchCallTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesToolSearchCallType value)
        {
            return value switch
            {
                ResponsesToolSearchCallType.ToolSearchCall => "tool_search_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesToolSearchCallType? ToEnum(string value)
        {
            return value switch
            {
                "tool_search_call" => ResponsesToolSearchCallType.ToolSearchCall,
                _ => null,
            };
        }
    }
}