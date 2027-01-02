
#nullable enable

namespace Together
{
    /// <summary>
    /// Groups related function tools under a shared namespace (such as an MCP server name). Function calls preserve the `namespace` field on the emitted `function_call` item.
    /// </summary>
    public sealed partial class ResponsesNamespaceTool
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesNamespaceToolTypeJsonConverter))]
        public global::Together.ResponsesNamespaceToolType Type { get; set; }

        /// <summary>
        /// Namespace identifier.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Optional description of the tool namespace.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Together.ResponsesFunctionTool> Tools { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesNamespaceTool" /> class.
        /// </summary>
        /// <param name="name">
        /// Namespace identifier.
        /// </param>
        /// <param name="tools"></param>
        /// <param name="type"></param>
        /// <param name="description">
        /// Optional description of the tool namespace.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesNamespaceTool(
            string name,
            global::System.Collections.Generic.IList<global::Together.ResponsesFunctionTool> tools,
            global::Together.ResponsesNamespaceToolType type,
            string? description)
        {
            this.Type = type;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Tools = tools ?? throw new global::System.ArgumentNullException(nameof(tools));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesNamespaceTool" /> class.
        /// </summary>
        public ResponsesNamespaceTool()
        {
        }

    }
}