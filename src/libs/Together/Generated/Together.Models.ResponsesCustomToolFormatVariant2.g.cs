
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponsesCustomToolFormatVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesCustomToolFormatVariant2TypeJsonConverter))]
        public global::Together.ResponsesCustomToolFormatVariant2Type Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("syntax")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesCustomToolFormatVariant2SyntaxJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Together.ResponsesCustomToolFormatVariant2Syntax Syntax { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("definition")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Definition { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesCustomToolFormatVariant2" /> class.
        /// </summary>
        /// <param name="syntax"></param>
        /// <param name="definition"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesCustomToolFormatVariant2(
            global::Together.ResponsesCustomToolFormatVariant2Syntax syntax,
            string definition,
            global::Together.ResponsesCustomToolFormatVariant2Type type)
        {
            this.Type = type;
            this.Syntax = syntax;
            this.Definition = definition ?? throw new global::System.ArgumentNullException(nameof(definition));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesCustomToolFormatVariant2" /> class.
        /// </summary>
        public ResponsesCustomToolFormatVariant2()
        {
        }

    }
}