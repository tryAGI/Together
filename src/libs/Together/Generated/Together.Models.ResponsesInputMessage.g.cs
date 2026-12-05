
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponsesInputMessage
    {
        /// <summary>
        /// Optional item type discriminator (`message`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesInputMessageTypeJsonConverter))]
        public global::Together.ResponsesInputMessageType? Type { get; set; }

        /// <summary>
        /// Message role.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesInputMessageRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Together.ResponsesInputMessageRole Role { get; set; }

        /// <summary>
        /// Message text or an array of structured content parts.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<global::Together.ResponsesInputContentPart>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Together.OneOf<string, global::System.Collections.Generic.IList<global::Together.ResponsesInputContentPart>> Content { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesInputMessage" /> class.
        /// </summary>
        /// <param name="role">
        /// Message role.
        /// </param>
        /// <param name="content">
        /// Message text or an array of structured content parts.
        /// </param>
        /// <param name="type">
        /// Optional item type discriminator (`message`).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesInputMessage(
            global::Together.ResponsesInputMessageRole role,
            global::Together.OneOf<string, global::System.Collections.Generic.IList<global::Together.ResponsesInputContentPart>> content,
            global::Together.ResponsesInputMessageType? type)
        {
            this.Type = type;
            this.Role = role;
            this.Content = content;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesInputMessage" /> class.
        /// </summary>
        public ResponsesInputMessage()
        {
        }

    }
}