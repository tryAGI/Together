
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesToolSearchOutputExecution
    {
        /// <summary>
        ///
        /// </summary>
        Client,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesToolSearchOutputExecutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesToolSearchOutputExecution value)
        {
            return value switch
            {
                ResponsesToolSearchOutputExecution.Client => "client",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesToolSearchOutputExecution? ToEnum(string value)
        {
            return value switch
            {
                "client" => ResponsesToolSearchOutputExecution.Client,
                _ => null,
            };
        }
    }
}