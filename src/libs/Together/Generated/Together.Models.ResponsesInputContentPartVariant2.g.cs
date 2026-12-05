
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponsesInputContentPartVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesInputContentPartVariant2TypeJsonConverter))]
        public global::Together.ResponsesInputContentPartVariant2Type Type { get; set; }

        /// <summary>
        /// HTTPS URL or base64 data URI of the image (supported on multimodal models such as `zai-org/GLM-5.3-Flash` and `deepseek-ai/DeepSeek-V4.1-Flash-1017`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ImageUrl { get; set; }

        /// <summary>
        /// Optional image detail hint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detail")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesInputContentPartVariant2DetailJsonConverter))]
        public global::Together.ResponsesInputContentPartVariant2Detail? Detail { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesInputContentPartVariant2" /> class.
        /// </summary>
        /// <param name="imageUrl">
        /// HTTPS URL or base64 data URI of the image (supported on multimodal models such as `zai-org/GLM-5.3-Flash` and `deepseek-ai/DeepSeek-V4.1-Flash-1017`).
        /// </param>
        /// <param name="type"></param>
        /// <param name="detail">
        /// Optional image detail hint.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesInputContentPartVariant2(
            string imageUrl,
            global::Together.ResponsesInputContentPartVariant2Type type,
            global::Together.ResponsesInputContentPartVariant2Detail? detail)
        {
            this.Type = type;
            this.ImageUrl = imageUrl ?? throw new global::System.ArgumentNullException(nameof(imageUrl));
            this.Detail = detail;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesInputContentPartVariant2" /> class.
        /// </summary>
        public ResponsesInputContentPartVariant2()
        {
        }

    }
}