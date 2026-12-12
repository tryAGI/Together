
#nullable enable

namespace Together
{
    /// <summary>
    /// A fixed commitment charge in a billing window, such as a reservation.
    /// </summary>
    public sealed partial class FixedBillingLineItem
    {
        /// <summary>
        /// A fixed commitment charge, such as a reservation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.FixedBillingLineItemTypeJsonConverter))]
        public global::Together.FixedBillingLineItemType Type { get; set; }

        /// <summary>
        /// Metronome product name (e.g. 'Serverless Inference - Input Tokens').
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("product_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProductName { get; set; }

        /// <summary>
        /// Total cost for this line item in USD as a decimal string.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cost")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Cost { get; set; }

        /// <summary>
        /// Rate-determining dimensions (varies by product). Passthrough from Metronome pricing group values.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pricing_dimensions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> PricingDimensions { get; set; }

        /// <summary>
        /// Resource identifiers for attribution, varying by product.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attributes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Attributes { get; set; }

        /// <summary>
        /// Credit covering this usage. Omitted for uncovered usage.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("applied_credit")]
        public global::Together.FixedBillingLineItemAppliedCredit? AppliedCredit { get; set; }

        /// <summary>
        /// True when the line item is one window's share of a fixed commitment spread across its billing period.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prorated")]
        public bool? Prorated { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FixedBillingLineItem" /> class.
        /// </summary>
        /// <param name="productName">
        /// Metronome product name (e.g. 'Serverless Inference - Input Tokens').
        /// </param>
        /// <param name="cost">
        /// Total cost for this line item in USD as a decimal string.
        /// </param>
        /// <param name="pricingDimensions">
        /// Rate-determining dimensions (varies by product). Passthrough from Metronome pricing group values.
        /// </param>
        /// <param name="attributes">
        /// Resource identifiers for attribution, varying by product.
        /// </param>
        /// <param name="type">
        /// A fixed commitment charge, such as a reservation.
        /// </param>
        /// <param name="appliedCredit">
        /// Credit covering this usage. Omitted for uncovered usage.
        /// </param>
        /// <param name="prorated">
        /// True when the line item is one window's share of a fixed commitment spread across its billing period.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FixedBillingLineItem(
            string productName,
            string cost,
            global::System.Collections.Generic.Dictionary<string, string> pricingDimensions,
            global::System.Collections.Generic.Dictionary<string, string> attributes,
            global::Together.FixedBillingLineItemType type,
            global::Together.FixedBillingLineItemAppliedCredit? appliedCredit,
            bool? prorated)
        {
            this.Type = type;
            this.ProductName = productName ?? throw new global::System.ArgumentNullException(nameof(productName));
            this.Cost = cost ?? throw new global::System.ArgumentNullException(nameof(cost));
            this.PricingDimensions = pricingDimensions ?? throw new global::System.ArgumentNullException(nameof(pricingDimensions));
            this.Attributes = attributes ?? throw new global::System.ArgumentNullException(nameof(attributes));
            this.AppliedCredit = appliedCredit;
            this.Prorated = prorated;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FixedBillingLineItem" /> class.
        /// </summary>
        public FixedBillingLineItem()
        {
        }

    }
}