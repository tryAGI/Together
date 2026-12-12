
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponsesReasoningItem
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesReasoningItemTypeJsonConverter))]
        public global::Together.ResponsesReasoningItemType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesReasoningItemStatusJsonConverter))]
        public global::Together.ResponsesReasoningItemStatus? Status { get; set; }

        /// <summary>
        /// Reasoning summary parts (always empty on Together).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        public global::System.Collections.Generic.IList<object>? Summary { get; set; }

        /// <summary>
        /// Full reasoning text parts emitted by reasoning-capable models.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        public global::System.Collections.Generic.IList<global::Together.ResponsesReasoningItemContentItem>? Content { get; set; }

        /// <summary>
        /// Base64-encoded copy of the reasoning text returned when `include` contains `reasoning.encrypted_content`. Can be replayed on subsequent turns in stateless conversations.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("encrypted_content")]
        public string? EncryptedContent { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesReasoningItem" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <param name="status"></param>
        /// <param name="summary">
        /// Reasoning summary parts (always empty on Together).
        /// </param>
        /// <param name="content">
        /// Full reasoning text parts emitted by reasoning-capable models.
        /// </param>
        /// <param name="encryptedContent">
        /// Base64-encoded copy of the reasoning text returned when `include` contains `reasoning.encrypted_content`. Can be replayed on subsequent turns in stateless conversations.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesReasoningItem(
            string id,
            global::Together.ResponsesReasoningItemType type,
            global::Together.ResponsesReasoningItemStatus? status,
            global::System.Collections.Generic.IList<object>? summary,
            global::System.Collections.Generic.IList<global::Together.ResponsesReasoningItemContentItem>? content,
            string? encryptedContent)
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Status = status;
            this.Summary = summary;
            this.Content = content;
            this.EncryptedContent = encryptedContent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesReasoningItem" /> class.
        /// </summary>
        public ResponsesReasoningItem()
        {
        }

    }
}