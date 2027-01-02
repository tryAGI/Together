
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponsesCustomTool
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesCustomToolTypeJsonConverter))]
        public global::Together.ResponsesCustomToolType Type { get; set; }

        /// <summary>
        /// Custom freeform tool name (for example `apply_patch`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Description of the custom tool.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Optional output format constraint for the freeform tool input (`text` or a `grammar` definition).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.OneOfJsonConverter<global::Together.ResponsesCustomToolFormatVariant1, global::Together.ResponsesCustomToolFormatVariant2>))]
        public global::Together.OneOf<global::Together.ResponsesCustomToolFormatVariant1, global::Together.ResponsesCustomToolFormatVariant2>? Format { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesCustomTool" /> class.
        /// </summary>
        /// <param name="name">
        /// Custom freeform tool name (for example `apply_patch`).
        /// </param>
        /// <param name="type"></param>
        /// <param name="description">
        /// Description of the custom tool.
        /// </param>
        /// <param name="format">
        /// Optional output format constraint for the freeform tool input (`text` or a `grammar` definition).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesCustomTool(
            string name,
            global::Together.ResponsesCustomToolType type,
            string? description,
            global::Together.OneOf<global::Together.ResponsesCustomToolFormatVariant1, global::Together.ResponsesCustomToolFormatVariant2>? format)
        {
            this.Type = type;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Format = format;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesCustomTool" /> class.
        /// </summary>
        public ResponsesCustomTool()
        {
        }

    }
}