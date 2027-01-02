
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesOutputMessageStatus
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        InProgress,
        /// <summary>
        ///
        /// </summary>
        Incomplete,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesOutputMessageStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesOutputMessageStatus value)
        {
            return value switch
            {
                ResponsesOutputMessageStatus.Completed => "completed",
                ResponsesOutputMessageStatus.InProgress => "in_progress",
                ResponsesOutputMessageStatus.Incomplete => "incomplete",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesOutputMessageStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => ResponsesOutputMessageStatus.Completed,
                "in_progress" => ResponsesOutputMessageStatus.InProgress,
                "incomplete" => ResponsesOutputMessageStatus.Incomplete,
                _ => null,
            };
        }
    }
}