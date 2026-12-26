
#nullable enable

namespace Together
{
    /// <summary>
    /// Reasoning configuration for reasoning-capable models. Exact effort behavior depends on the selected model's chat template.
    /// </summary>
    public sealed partial class ResponsesReasoningConfig
    {
        /// <summary>
        /// Controls how much reasoning effort the model applies.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("effort")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesReasoningConfigEffortJsonConverter))]
        public global::Together.ResponsesReasoningConfigEffort? Effort { get; set; }

        /// <summary>
        /// Accepted for OpenAI SDK compatibility. Together returns full reasoning text in `reasoning.content` and leaves `reasoning.summary` empty.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesReasoningConfigSummaryJsonConverter))]
        public global::Together.ResponsesReasoningConfigSummary? Summary { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesReasoningConfig" /> class.
        /// </summary>
        /// <param name="effort">
        /// Controls how much reasoning effort the model applies.
        /// </param>
        /// <param name="summary">
        /// Accepted for OpenAI SDK compatibility. Together returns full reasoning text in `reasoning.content` and leaves `reasoning.summary` empty.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesReasoningConfig(
            global::Together.ResponsesReasoningConfigEffort? effort,
            global::Together.ResponsesReasoningConfigSummary? summary)
        {
            this.Effort = effort;
            this.Summary = summary;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesReasoningConfig" /> class.
        /// </summary>
        public ResponsesReasoningConfig()
        {
        }

    }
}