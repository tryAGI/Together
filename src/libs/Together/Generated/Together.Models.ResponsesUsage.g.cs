
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponsesUsage
    {
        /// <summary>
        /// Total input tokens processed, including cached tokens.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int InputTokens { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_tokens_details")]
        public global::Together.ResponsesUsageInputTokensDetails? InputTokensDetails { get; set; }

        /// <summary>
        /// Total generated tokens, including reasoning tokens.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int OutputTokens { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_tokens_details")]
        public global::Together.ResponsesUsageOutputTokensDetails? OutputTokensDetails { get; set; }

        /// <summary>
        /// Sum of `input_tokens` and `output_tokens`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int TotalTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesUsage" /> class.
        /// </summary>
        /// <param name="inputTokens">
        /// Total input tokens processed, including cached tokens.
        /// </param>
        /// <param name="outputTokens">
        /// Total generated tokens, including reasoning tokens.
        /// </param>
        /// <param name="totalTokens">
        /// Sum of `input_tokens` and `output_tokens`.
        /// </param>
        /// <param name="inputTokensDetails"></param>
        /// <param name="outputTokensDetails"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesUsage(
            int inputTokens,
            int outputTokens,
            int totalTokens,
            global::Together.ResponsesUsageInputTokensDetails? inputTokensDetails,
            global::Together.ResponsesUsageOutputTokensDetails? outputTokensDetails)
        {
            this.InputTokens = inputTokens;
            this.InputTokensDetails = inputTokensDetails;
            this.OutputTokens = outputTokens;
            this.OutputTokensDetails = outputTokensDetails;
            this.TotalTokens = totalTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesUsage" /> class.
        /// </summary>
        public ResponsesUsage()
        {
        }

    }
}