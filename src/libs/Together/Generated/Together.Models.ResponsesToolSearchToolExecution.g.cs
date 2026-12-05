
#nullable enable

namespace Together
{
    /// <summary>
    /// Must be `client`; server-hosted tool search is not supported.<br/>
    /// Default Value: client
    /// </summary>
    public enum ResponsesToolSearchToolExecution
    {
        /// <summary>
        ///
        /// </summary>
        Client,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesToolSearchToolExecutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesToolSearchToolExecution value)
        {
            return value switch
            {
                ResponsesToolSearchToolExecution.Client => "client",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesToolSearchToolExecution? ToEnum(string value)
        {
            return value switch
            {
                "client" => ResponsesToolSearchToolExecution.Client,
                _ => null,
            };
        }
    }
}