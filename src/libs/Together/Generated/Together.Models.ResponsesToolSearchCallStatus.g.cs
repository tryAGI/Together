
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesToolSearchCallStatus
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
    public static class ResponsesToolSearchCallStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesToolSearchCallStatus value)
        {
            return value switch
            {
                ResponsesToolSearchCallStatus.Completed => "completed",
                ResponsesToolSearchCallStatus.InProgress => "in_progress",
                ResponsesToolSearchCallStatus.Incomplete => "incomplete",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesToolSearchCallStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => ResponsesToolSearchCallStatus.Completed,
                "in_progress" => ResponsesToolSearchCallStatus.InProgress,
                "incomplete" => ResponsesToolSearchCallStatus.Incomplete,
                _ => null,
            };
        }
    }
}