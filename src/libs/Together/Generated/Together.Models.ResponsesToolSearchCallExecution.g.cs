
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesToolSearchCallExecution
    {
        /// <summary>
        ///
        /// </summary>
        Client,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesToolSearchCallExecutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesToolSearchCallExecution value)
        {
            return value switch
            {
                ResponsesToolSearchCallExecution.Client => "client",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesToolSearchCallExecution? ToEnum(string value)
        {
            return value switch
            {
                "client" => ResponsesToolSearchCallExecution.Client,
                _ => null,
            };
        }
    }
}