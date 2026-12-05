
#nullable enable

namespace Together
{
    /// <summary>
    /// Declares a client-executed deferred tool discovery tool. When the model emits a `tool_search_call`, the client resolves matching schemas locally and returns them in a `tool_search_output` item on the next turn.
    /// </summary>
    public sealed partial class ResponsesToolSearchTool
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesToolSearchToolTypeJsonConverter))]
        public global::Together.ResponsesToolSearchToolType Type { get; set; }

        /// <summary>
        /// Must be `client`; server-hosted tool search is not supported.<br/>
        /// Default Value: client
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesToolSearchToolExecutionJsonConverter))]
        public global::Together.ResponsesToolSearchToolExecution? Execution { get; set; }

        /// <summary>
        /// Optional description of the client search tool.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Optional JSON Schema for the search query arguments.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parameters")]
        public object? Parameters { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesToolSearchTool" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="execution">
        /// Must be `client`; server-hosted tool search is not supported.<br/>
        /// Default Value: client
        /// </param>
        /// <param name="description">
        /// Optional description of the client search tool.
        /// </param>
        /// <param name="parameters">
        /// Optional JSON Schema for the search query arguments.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesToolSearchTool(
            global::Together.ResponsesToolSearchToolType type,
            global::Together.ResponsesToolSearchToolExecution? execution,
            string? description,
            object? parameters)
        {
            this.Type = type;
            this.Execution = execution;
            this.Description = description;
            this.Parameters = parameters;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesToolSearchTool" /> class.
        /// </summary>
        public ResponsesToolSearchTool()
        {
        }

    }
}