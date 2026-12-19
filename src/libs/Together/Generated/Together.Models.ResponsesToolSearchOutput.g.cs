
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponsesToolSearchOutput
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesToolSearchOutputTypeJsonConverter))]
        public global::Together.ResponsesToolSearchOutputType Type { get; set; }

        /// <summary>
        /// Identifier matching the prior `tool_search_call.call_id`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CallId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesToolSearchOutputExecutionJsonConverter))]
        public global::Together.ResponsesToolSearchOutputExecution? Execution { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesToolSearchOutputStatusJsonConverter))]
        public global::Together.ResponsesToolSearchOutputStatus? Status { get; set; }

        /// <summary>
        /// Matching tool definitions discovered by the client to load for the next turn.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Together.OneOf<global::Together.ResponsesFunctionTool, global::Together.ResponsesNamespaceTool>> Tools { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesToolSearchOutput" /> class.
        /// </summary>
        /// <param name="callId">
        /// Identifier matching the prior `tool_search_call.call_id`.
        /// </param>
        /// <param name="tools">
        /// Matching tool definitions discovered by the client to load for the next turn.
        /// </param>
        /// <param name="type"></param>
        /// <param name="execution"></param>
        /// <param name="status"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesToolSearchOutput(
            string callId,
            global::System.Collections.Generic.IList<global::Together.OneOf<global::Together.ResponsesFunctionTool, global::Together.ResponsesNamespaceTool>> tools,
            global::Together.ResponsesToolSearchOutputType type,
            global::Together.ResponsesToolSearchOutputExecution? execution,
            global::Together.ResponsesToolSearchOutputStatus? status)
        {
            this.Type = type;
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Execution = execution;
            this.Status = status;
            this.Tools = tools ?? throw new global::System.ArgumentNullException(nameof(tools));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesToolSearchOutput" /> class.
        /// </summary>
        public ResponsesToolSearchOutput()
        {
        }

    }
}