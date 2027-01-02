
#nullable enable

namespace Together
{
    /// <summary>
    /// Message role.
    /// </summary>
    public enum ResponsesInputMessageRole
    {
        /// <summary>
        ///
        /// </summary>
        Assistant,
        /// <summary>
        ///
        /// </summary>
        Developer,
        /// <summary>
        ///
        /// </summary>
        System,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesInputMessageRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesInputMessageRole value)
        {
            return value switch
            {
                ResponsesInputMessageRole.Assistant => "assistant",
                ResponsesInputMessageRole.Developer => "developer",
                ResponsesInputMessageRole.System => "system",
                ResponsesInputMessageRole.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesInputMessageRole? ToEnum(string value)
        {
            return value switch
            {
                "assistant" => ResponsesInputMessageRole.Assistant,
                "developer" => ResponsesInputMessageRole.Developer,
                "system" => ResponsesInputMessageRole.System,
                "user" => ResponsesInputMessageRole.User,
                _ => null,
            };
        }
    }
}