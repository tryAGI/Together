
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponsesTextConfigFormatVariant3
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesTextConfigFormatVariant3TypeJsonConverter))]
        public global::Together.ResponsesTextConfigFormatVariant3Type Type { get; set; }

        /// <summary>
        /// Name identifying the JSON schema.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Optional description of the expected output schema.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// JSON Schema constraining the model output.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("schema")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Schema { get; set; }

        /// <summary>
        /// Whether to enforce strict schema conformance.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("strict")]
        public bool? Strict { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesTextConfigFormatVariant3" /> class.
        /// </summary>
        /// <param name="name">
        /// Name identifying the JSON schema.
        /// </param>
        /// <param name="schema">
        /// JSON Schema constraining the model output.
        /// </param>
        /// <param name="type"></param>
        /// <param name="description">
        /// Optional description of the expected output schema.
        /// </param>
        /// <param name="strict">
        /// Whether to enforce strict schema conformance.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesTextConfigFormatVariant3(
            string name,
            object schema,
            global::Together.ResponsesTextConfigFormatVariant3Type type,
            string? description,
            bool? strict)
        {
            this.Type = type;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Schema = schema ?? throw new global::System.ArgumentNullException(nameof(schema));
            this.Strict = strict;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesTextConfigFormatVariant3" /> class.
        /// </summary>
        public ResponsesTextConfigFormatVariant3()
        {
        }

    }
}