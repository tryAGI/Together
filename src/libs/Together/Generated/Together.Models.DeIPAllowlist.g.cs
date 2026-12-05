
#nullable enable

namespace Together
{
    /// <summary>
    /// Addresses allowed to call an endpoint for inference. While an endpoint has a list, inference requests from an address not on it are refused with HTTP 403.
    /// </summary>
    public sealed partial class DeIPAllowlist
    {
        /// <summary>
        /// At most 200 IPv4 or IPv6 addresses or CIDR ranges, such as `203.0.113.7` or `203.0.113.0/24`. Responses return each entry as a CIDR range in canonical form (`203.0.113.7/32`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cidrs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Cidrs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeIPAllowlist" /> class.
        /// </summary>
        /// <param name="cidrs">
        /// At most 200 IPv4 or IPv6 addresses or CIDR ranges, such as `203.0.113.7` or `203.0.113.0/24`. Responses return each entry as a CIDR range in canonical form (`203.0.113.7/32`).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeIPAllowlist(
            global::System.Collections.Generic.IList<string> cidrs)
        {
            this.Cidrs = cidrs ?? throw new global::System.ArgumentNullException(nameof(cidrs));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeIPAllowlist" /> class.
        /// </summary>
        public DeIPAllowlist()
        {
        }

    }
}