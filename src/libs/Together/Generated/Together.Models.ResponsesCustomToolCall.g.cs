
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponsesCustomToolCall
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesCustomToolCallTypeJsonConverter))]
        public global::Together.ResponsesCustomToolCallType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Call identifier to match with the corresponding `custom_tool_call_output` item.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CallId { get; set; }

        /// <summary>
        /// Name of the custom tool to invoke.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Raw freeform input string generated for the custom tool.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Input { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesCustomToolCallStatusJsonConverter))]
        public global::Together.ResponsesCustomToolCallStatus? Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesCustomToolCall" /> class.
        /// </summary>
        /// <param name="callId">
        /// Call identifier to match with the corresponding `custom_tool_call_output` item.
        /// </param>
        /// <param name="name">
        /// Name of the custom tool to invoke.
        /// </param>
        /// <param name="input">
        /// Raw freeform input string generated for the custom tool.
        /// </param>
        /// <param name="type"></param>
        /// <param name="id"></param>
        /// <param name="status"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesCustomToolCall(
            string callId,
            string name,
            string input,
            global::Together.ResponsesCustomToolCallType type,
            string? id,
            global::Together.ResponsesCustomToolCallStatus? status)
        {
            this.Type = type;
            this.Id = id;
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Input = input ?? throw new global::System.ArgumentNullException(nameof(input));
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesCustomToolCall" /> class.
        /// </summary>
        public ResponsesCustomToolCall()
        {
        }

    }
}