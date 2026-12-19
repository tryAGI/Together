
#nullable enable

namespace Together
{
    /// <summary>
    /// Places the stability information captured while sampling one sequence on a run of a training sample's target tokens.
    /// </summary>
    public sealed partial class RlStabilityInfoSegment
    {
        /// <summary>
        /// The `capture_key` returned with the sampled sequence, relayed unchanged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// Index in this sample's `target_tokens` of the sequence's first generated token.<br/>
        /// Example: 12
        /// </summary>
        /// <example>12</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("offset")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Offset { get; set; }

        /// <summary>
        /// Number of the sequence's generated tokens to place, starting from its first. Defaults to all of them; set it lower when this sample keeps only the start of the sequence.<br/>
        /// Example: 512
        /// </summary>
        /// <example>512</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("length")]
        public int? Length { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RlStabilityInfoSegment" /> class.
        /// </summary>
        /// <param name="key">
        /// The `capture_key` returned with the sampled sequence, relayed unchanged.
        /// </param>
        /// <param name="offset">
        /// Index in this sample's `target_tokens` of the sequence's first generated token.<br/>
        /// Example: 12
        /// </param>
        /// <param name="length">
        /// Number of the sequence's generated tokens to place, starting from its first. Defaults to all of them; set it lower when this sample keeps only the start of the sequence.<br/>
        /// Example: 512
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RlStabilityInfoSegment(
            string key,
            int offset,
            int? length)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Offset = offset;
            this.Length = length;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RlStabilityInfoSegment" /> class.
        /// </summary>
        public RlStabilityInfoSegment()
        {
        }

    }
}