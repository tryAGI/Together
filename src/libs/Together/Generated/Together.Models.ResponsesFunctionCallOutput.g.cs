
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponsesFunctionCallOutput
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesFunctionCallOutputTypeJsonConverter))]
        public global::Together.ResponsesFunctionCallOutputType Type { get; set; }

        /// <summary>
        /// Identifier matching the prior `function_call.call_id`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CallId { get; set; }

        /// <summary>
        /// Result of executing the function, as a string or array of text/image content parts.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<global::Together.ResponsesInputContentPart>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Together.OneOf<string, global::System.Collections.Generic.IList<global::Together.ResponsesInputContentPart>> Output { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesFunctionCallOutput" /> class.
        /// </summary>
        /// <param name="callId">
        /// Identifier matching the prior `function_call.call_id`.
        /// </param>
        /// <param name="output">
        /// Result of executing the function, as a string or array of text/image content parts.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesFunctionCallOutput(
            string callId,
            global::Together.OneOf<string, global::System.Collections.Generic.IList<global::Together.ResponsesInputContentPart>> output,
            global::Together.ResponsesFunctionCallOutputType type)
        {
            this.Type = type;
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Output = output;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesFunctionCallOutput" /> class.
        /// </summary>
        public ResponsesFunctionCallOutput()
        {
        }

    }
}