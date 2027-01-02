
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RlTrainingSample
    {
        /// <summary>
        /// Model input
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_input")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Together.RlModelInput ModelInput { get; set; }

        /// <summary>
        /// Per-token loss tensors keyed by name. Include `target_tokens` and the inputs required by the selected loss. Each tensor must declare `int64` or `float32`, be one-dimensional, and have the same length.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("loss_fn_inputs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Together.RlTensorData> LossFnInputs { get; set; }

        /// <summary>
        /// Opaque key returned with a sampled sequence. Pass it unchanged with the corresponding training sample to reuse the same expert selections. The selections must cover the entire training sample or all but its final token. Training fails if the key is no longer available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("routed_experts_key")]
        public string? RoutedExpertsKey { get; set; }

        /// <summary>
        /// The stability information captured while sampling the sequences this training sample contains, for LOSS_TYPE_SCORE_CENTERING: one segment per sampled sequence, placing that sequence's `capture_key` on the target tokens it produced. Each segment names a capture by its key rather than carrying the captured information. Segments must not overlap, and together must cover every target token the loss trains on: every token with a non-zero weight or mask, or every token when the sample has neither. At every such token, the target must be the token that was sampled there, and `logprobs` must hold the log-probability sampling returned for it, to within 1e-4. All captures in one training request must use the same sampling temperature. A capture is held on a best-effort basis, so a training operation naming one that is no longer held fails. At most 1024 segments. Required, with at least one segment in every sample, under LOSS_TYPE_SCORE_CENTERING; omit it for every other loss and for custom forward-backward.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stability_info_segments")]
        public global::System.Collections.Generic.IList<global::Together.RlStabilityInfoSegment>? StabilityInfoSegments { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RlTrainingSample" /> class.
        /// </summary>
        /// <param name="modelInput">
        /// Model input
        /// </param>
        /// <param name="lossFnInputs">
        /// Per-token loss tensors keyed by name. Include `target_tokens` and the inputs required by the selected loss. Each tensor must declare `int64` or `float32`, be one-dimensional, and have the same length.
        /// </param>
        /// <param name="routedExpertsKey">
        /// Opaque key returned with a sampled sequence. Pass it unchanged with the corresponding training sample to reuse the same expert selections. The selections must cover the entire training sample or all but its final token. Training fails if the key is no longer available.
        /// </param>
        /// <param name="stabilityInfoSegments">
        /// The stability information captured while sampling the sequences this training sample contains, for LOSS_TYPE_SCORE_CENTERING: one segment per sampled sequence, placing that sequence's `capture_key` on the target tokens it produced. Each segment names a capture by its key rather than carrying the captured information. Segments must not overlap, and together must cover every target token the loss trains on: every token with a non-zero weight or mask, or every token when the sample has neither. At every such token, the target must be the token that was sampled there, and `logprobs` must hold the log-probability sampling returned for it, to within 1e-4. All captures in one training request must use the same sampling temperature. A capture is held on a best-effort basis, so a training operation naming one that is no longer held fails. At most 1024 segments. Required, with at least one segment in every sample, under LOSS_TYPE_SCORE_CENTERING; omit it for every other loss and for custom forward-backward.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RlTrainingSample(
            global::Together.RlModelInput modelInput,
            global::System.Collections.Generic.Dictionary<string, global::Together.RlTensorData> lossFnInputs,
            string? routedExpertsKey,
            global::System.Collections.Generic.IList<global::Together.RlStabilityInfoSegment>? stabilityInfoSegments)
        {
            this.ModelInput = modelInput ?? throw new global::System.ArgumentNullException(nameof(modelInput));
            this.LossFnInputs = lossFnInputs ?? throw new global::System.ArgumentNullException(nameof(lossFnInputs));
            this.RoutedExpertsKey = routedExpertsKey;
            this.StabilityInfoSegments = stabilityInfoSegments;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RlTrainingSample" /> class.
        /// </summary>
        public RlTrainingSample()
        {
        }

    }
}