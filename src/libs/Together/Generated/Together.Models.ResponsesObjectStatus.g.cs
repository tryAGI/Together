
#nullable enable

namespace Together
{
    /// <summary>
    /// Terminal or in-progress status of the response.
    /// </summary>
    public enum ResponsesObjectStatus
    {
        /// <summary>
        ///
        /// </summary>
        Cancelled,
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        InProgress,
        /// <summary>
        ///
        /// </summary>
        Incomplete,
        /// <summary>
        ///
        /// </summary>
        Queued,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesObjectStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesObjectStatus value)
        {
            return value switch
            {
                ResponsesObjectStatus.Cancelled => "cancelled",
                ResponsesObjectStatus.Completed => "completed",
                ResponsesObjectStatus.Failed => "failed",
                ResponsesObjectStatus.InProgress => "in_progress",
                ResponsesObjectStatus.Incomplete => "incomplete",
                ResponsesObjectStatus.Queued => "queued",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesObjectStatus? ToEnum(string value)
        {
            return value switch
            {
                "cancelled" => ResponsesObjectStatus.Cancelled,
                "completed" => ResponsesObjectStatus.Completed,
                "failed" => ResponsesObjectStatus.Failed,
                "in_progress" => ResponsesObjectStatus.InProgress,
                "incomplete" => ResponsesObjectStatus.Incomplete,
                "queued" => ResponsesObjectStatus.Queued,
                _ => null,
            };
        }
    }
}