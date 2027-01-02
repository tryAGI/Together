
#nullable enable

namespace Together
{
    /// <summary>
    /// Details explaining why a response ended with `status` set to `incomplete` (for example `max_output_tokens`).
    /// </summary>
    public sealed partial class ResponsesObjectIncompleteDetails
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesObjectIncompleteDetails" /> class.
        /// </summary>
        /// <param name="reason"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesObjectIncompleteDetails(
            string? reason)
        {
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesObjectIncompleteDetails" /> class.
        /// </summary>
        public ResponsesObjectIncompleteDetails()
        {
        }

    }
}