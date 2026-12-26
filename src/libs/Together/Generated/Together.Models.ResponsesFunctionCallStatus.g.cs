
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesFunctionCallStatus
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
    public static class ResponsesFunctionCallStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesFunctionCallStatus value)
        {
            return value switch
            {
                ResponsesFunctionCallStatus.Completed => "completed",
                ResponsesFunctionCallStatus.InProgress => "in_progress",
                ResponsesFunctionCallStatus.Incomplete => "incomplete",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesFunctionCallStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => ResponsesFunctionCallStatus.Completed,
                "in_progress" => ResponsesFunctionCallStatus.InProgress,
                "incomplete" => ResponsesFunctionCallStatus.Incomplete,
                _ => null,
            };
        }
    }
}