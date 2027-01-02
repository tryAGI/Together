
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponsesFunctionTool
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesFunctionToolTypeJsonConverter))]
        public global::Together.ResponsesFunctionToolType Type { get; set; }

        /// <summary>
        /// Function name the model will call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Description of what the function does and when to call it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// JSON Schema object describing the function arguments.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parameters")]
        public object? Parameters { get; set; }

        /// <summary>
        /// Whether to enforce strict JSON Schema adherence on generated arguments.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("strict")]
        public bool? Strict { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesFunctionTool" /> class.
        /// </summary>
        /// <param name="name">
        /// Function name the model will call.
        /// </param>
        /// <param name="type"></param>
        /// <param name="description">
        /// Description of what the function does and when to call it.
        /// </param>
        /// <param name="parameters">
        /// JSON Schema object describing the function arguments.
        /// </param>
        /// <param name="strict">
        /// Whether to enforce strict JSON Schema adherence on generated arguments.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesFunctionTool(
            string name,
            global::Together.ResponsesFunctionToolType type,
            string? description,
            object? parameters,
            bool? strict)
        {
            this.Type = type;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Parameters = parameters;
            this.Strict = strict;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesFunctionTool" /> class.
        /// </summary>
        public ResponsesFunctionTool()
        {
        }

    }
}