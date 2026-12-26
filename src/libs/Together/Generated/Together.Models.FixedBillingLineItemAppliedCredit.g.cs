
#nullable enable

namespace Together
{
    /// <summary>
    /// Credit covering this usage. Omitted for uncovered usage.
    /// </summary>
    public sealed partial class FixedBillingLineItemAppliedCredit
    {
        /// <summary>
        /// Kind of credit covering this line item.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.FixedBillingLineItemAppliedCreditTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Together.FixedBillingLineItemAppliedCreditType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FixedBillingLineItemAppliedCredit" /> class.
        /// </summary>
        /// <param name="type">
        /// Kind of credit covering this line item.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FixedBillingLineItemAppliedCredit(
            global::Together.FixedBillingLineItemAppliedCreditType type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FixedBillingLineItemAppliedCredit" /> class.
        /// </summary>
        public FixedBillingLineItemAppliedCredit()
        {
        }

    }
}