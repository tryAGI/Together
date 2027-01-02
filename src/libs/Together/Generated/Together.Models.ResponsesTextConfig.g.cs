
#nullable enable

namespace Together
{
    /// <summary>
    /// Controls the format and verbosity of generated text output.
    /// </summary>
    public sealed partial class ResponsesTextConfig
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.OneOfJsonConverter<global::Together.ResponsesTextConfigFormatVariant1, global::Together.ResponsesTextConfigFormatVariant2, global::Together.ResponsesTextConfigFormatVariant3>))]
        public global::Together.OneOf<global::Together.ResponsesTextConfigFormatVariant1, global::Together.ResponsesTextConfigFormatVariant2, global::Together.ResponsesTextConfigFormatVariant3>? Format { get; set; }

        /// <summary>
        /// Optional output verbosity hint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("verbosity")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesTextConfigVerbosityJsonConverter))]
        public global::Together.ResponsesTextConfigVerbosity? Verbosity { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesTextConfig" /> class.
        /// </summary>
        /// <param name="format"></param>
        /// <param name="verbosity">
        /// Optional output verbosity hint.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesTextConfig(
            global::Together.OneOf<global::Together.ResponsesTextConfigFormatVariant1, global::Together.ResponsesTextConfigFormatVariant2, global::Together.ResponsesTextConfigFormatVariant3>? format,
            global::Together.ResponsesTextConfigVerbosity? verbosity)
        {
            this.Format = format;
            this.Verbosity = verbosity;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesTextConfig" /> class.
        /// </summary>
        public ResponsesTextConfig()
        {
        }

    }
}