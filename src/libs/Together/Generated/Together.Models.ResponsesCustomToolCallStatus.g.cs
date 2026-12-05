
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesCustomToolCallStatus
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
    public static class ResponsesCustomToolCallStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesCustomToolCallStatus value)
        {
            return value switch
            {
                ResponsesCustomToolCallStatus.Completed => "completed",
                ResponsesCustomToolCallStatus.InProgress => "in_progress",
                ResponsesCustomToolCallStatus.Incomplete => "incomplete",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesCustomToolCallStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => ResponsesCustomToolCallStatus.Completed,
                "in_progress" => ResponsesCustomToolCallStatus.InProgress,
                "incomplete" => ResponsesCustomToolCallStatus.Incomplete,
                _ => null,
            };
        }
    }
}