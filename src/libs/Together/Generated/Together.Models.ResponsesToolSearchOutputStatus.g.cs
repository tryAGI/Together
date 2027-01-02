
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesToolSearchOutputStatus
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        Incomplete,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesToolSearchOutputStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesToolSearchOutputStatus value)
        {
            return value switch
            {
                ResponsesToolSearchOutputStatus.Completed => "completed",
                ResponsesToolSearchOutputStatus.Incomplete => "incomplete",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesToolSearchOutputStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => ResponsesToolSearchOutputStatus.Completed,
                "incomplete" => ResponsesToolSearchOutputStatus.Incomplete,
                _ => null,
            };
        }
    }
}