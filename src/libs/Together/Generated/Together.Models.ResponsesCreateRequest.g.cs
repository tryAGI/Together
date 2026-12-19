
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponsesCreateRequest
    {
        /// <summary>
        /// Model ID to run inference against (for example `zai-org/GLM-5.3`, `zai-org/GLM-5.3-Flash`, `zai-org/GLM-5.2`, or `deepseek-ai/DeepSeek-V4.1-Flash-1017`), or a dedicated endpoint name when calling `https://api-inference.together.ai/v1/responses`.<br/>
        /// Example: zai-org/GLM-5.3
        /// </summary>
        /// <example>zai-org/GLM-5.3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// A prompt string or an array of input items representing the full conversation history. Because requests are stateless, include prior user messages, model `output` items, and any tool outputs on each follow-up request.<br/>
        /// Example: Explain what a mixture-of-experts model is in two sentences.
        /// </summary>
        /// <example>Explain what a mixture-of-experts model is in two sentences.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<global::Together.ResponsesInputItem>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Together.OneOf<string, global::System.Collections.Generic.IList<global::Together.ResponsesInputItem>> Input { get; set; }

        /// <summary>
        /// System-level instructions inserted before the conversation `input`.<br/>
        /// Example: Answer concisely.
        /// </summary>
        /// <example>Answer concisely.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        /// Upper bound on the number of generated tokens, including reasoning tokens.<br/>
        /// Example: 1024
        /// </summary>
        /// <example>1024</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_output_tokens")]
        public int? MaxOutputTokens { get; set; }

        /// <summary>
        /// Sampling temperature between 0 and 2. Higher values increase randomness.<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("temperature")]
        public float? Temperature { get; set; }

        /// <summary>
        /// Nucleus sampling threshold between 0 and 1.<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("top_p")]
        public float? TopP { get; set; }

        /// <summary>
        /// When `true`, streams Server-Sent Events (`text/event-stream`) as output items are generated instead of returning a single JSON response.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stream")]
        public bool? Stream { get; set; }

        /// <summary>
        /// Client-executed tools the model may call. Hosted server-side tools (such as `file_search`, `code_interpreter`, `image_generation`, `computer_use_preview`, and remote `mcp` URLs) are not supported.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::System.Collections.Generic.IList<global::Together.ResponsesTool>? Tools { get; set; }

        /// <summary>
        /// Controls whether and which tool the model calls (`auto`, `required`, `none`, or a specific named function).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_choice")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesToolChoiceJsonConverter))]
        public global::Together.ResponsesToolChoice? ToolChoice { get; set; }

        /// <summary>
        /// Whether the model may emit multiple tool calls in a single response turn.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parallel_tool_calls")]
        public bool? ParallelToolCalls { get; set; }

        /// <summary>
        /// Controls the format and verbosity of generated text output.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public global::Together.ResponsesTextConfig? Text { get; set; }

        /// <summary>
        /// Reasoning configuration for reasoning-capable models. Exact effort behavior depends on the selected model's chat template.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning")]
        public global::Together.ResponsesReasoningConfig? Reasoning { get; set; }

        /// <summary>
        /// Additional fields to include in the response output. Passing `reasoning.encrypted_content` returns a base64-encoded copy of the reasoning text on `reasoning` items for stateless multi-turn replay (not encrypted).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include")]
        public global::System.Collections.Generic.IList<global::Together.ResponsesCreateRequestIncludeItem>? Include { get; set; }

        /// <summary>
        /// Stable routing key (such as a conversation or session ID) used to route related requests together and improve automatic prefix cache hit rates.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_cache_key")]
        public string? PromptCacheKey { get; set; }

        /// <summary>
        /// Penalty applied to tokens based on their existing frequency in the generated text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("frequency_penalty")]
        public float? FrequencyPenalty { get; set; }

        /// <summary>
        /// Penalty applied to tokens that have already appeared in the generated text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("presence_penalty")]
        public float? PresencePenalty { get; set; }

        /// <summary>
        /// Number of most likely tokens to return log probabilities for at each position.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("top_logprobs")]
        public int? TopLogprobs { get; set; }

        /// <summary>
        /// Context truncation strategy when input approaches the model context window.<br/>
        /// Default Value: disabled
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("truncation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Together.JsonConverters.ResponsesCreateRequestTruncationJsonConverter))]
        public global::Together.ResponsesCreateRequestTruncation? Truncation { get; set; }

        /// <summary>
        /// Up to 16 string key-value pairs echoed back on the response object.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::System.Collections.Generic.Dictionary<string, string>? Metadata { get; set; }

        /// <summary>
        /// Accepted for OpenAI SDK compatibility. Together serves Responses statelessly and does not persist responses even when `store` is `true`.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("store")]
        public bool? Store { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesCreateRequest" /> class.
        /// </summary>
        /// <param name="model">
        /// Model ID to run inference against (for example `zai-org/GLM-5.3`, `zai-org/GLM-5.3-Flash`, `zai-org/GLM-5.2`, or `deepseek-ai/DeepSeek-V4.1-Flash-1017`), or a dedicated endpoint name when calling `https://api-inference.together.ai/v1/responses`.<br/>
        /// Example: zai-org/GLM-5.3
        /// </param>
        /// <param name="input">
        /// A prompt string or an array of input items representing the full conversation history. Because requests are stateless, include prior user messages, model `output` items, and any tool outputs on each follow-up request.<br/>
        /// Example: Explain what a mixture-of-experts model is in two sentences.
        /// </param>
        /// <param name="instructions">
        /// System-level instructions inserted before the conversation `input`.<br/>
        /// Example: Answer concisely.
        /// </param>
        /// <param name="maxOutputTokens">
        /// Upper bound on the number of generated tokens, including reasoning tokens.<br/>
        /// Example: 1024
        /// </param>
        /// <param name="temperature">
        /// Sampling temperature between 0 and 2. Higher values increase randomness.<br/>
        /// Example: 1
        /// </param>
        /// <param name="topP">
        /// Nucleus sampling threshold between 0 and 1.<br/>
        /// Example: 1
        /// </param>
        /// <param name="stream">
        /// When `true`, streams Server-Sent Events (`text/event-stream`) as output items are generated instead of returning a single JSON response.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="tools">
        /// Client-executed tools the model may call. Hosted server-side tools (such as `file_search`, `code_interpreter`, `image_generation`, `computer_use_preview`, and remote `mcp` URLs) are not supported.
        /// </param>
        /// <param name="toolChoice">
        /// Controls whether and which tool the model calls (`auto`, `required`, `none`, or a specific named function).
        /// </param>
        /// <param name="parallelToolCalls">
        /// Whether the model may emit multiple tool calls in a single response turn.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="text">
        /// Controls the format and verbosity of generated text output.
        /// </param>
        /// <param name="reasoning">
        /// Reasoning configuration for reasoning-capable models. Exact effort behavior depends on the selected model's chat template.
        /// </param>
        /// <param name="include">
        /// Additional fields to include in the response output. Passing `reasoning.encrypted_content` returns a base64-encoded copy of the reasoning text on `reasoning` items for stateless multi-turn replay (not encrypted).
        /// </param>
        /// <param name="promptCacheKey">
        /// Stable routing key (such as a conversation or session ID) used to route related requests together and improve automatic prefix cache hit rates.
        /// </param>
        /// <param name="frequencyPenalty">
        /// Penalty applied to tokens based on their existing frequency in the generated text.
        /// </param>
        /// <param name="presencePenalty">
        /// Penalty applied to tokens that have already appeared in the generated text.
        /// </param>
        /// <param name="topLogprobs">
        /// Number of most likely tokens to return log probabilities for at each position.
        /// </param>
        /// <param name="truncation">
        /// Context truncation strategy when input approaches the model context window.<br/>
        /// Default Value: disabled
        /// </param>
        /// <param name="metadata">
        /// Up to 16 string key-value pairs echoed back on the response object.
        /// </param>
        /// <param name="store">
        /// Accepted for OpenAI SDK compatibility. Together serves Responses statelessly and does not persist responses even when `store` is `true`.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesCreateRequest(
            string model,
            global::Together.OneOf<string, global::System.Collections.Generic.IList<global::Together.ResponsesInputItem>> input,
            string? instructions,
            int? maxOutputTokens,
            float? temperature,
            float? topP,
            bool? stream,
            global::System.Collections.Generic.IList<global::Together.ResponsesTool>? tools,
            global::Together.ResponsesToolChoice? toolChoice,
            bool? parallelToolCalls,
            global::Together.ResponsesTextConfig? text,
            global::Together.ResponsesReasoningConfig? reasoning,
            global::System.Collections.Generic.IList<global::Together.ResponsesCreateRequestIncludeItem>? include,
            string? promptCacheKey,
            float? frequencyPenalty,
            float? presencePenalty,
            int? topLogprobs,
            global::Together.ResponsesCreateRequestTruncation? truncation,
            global::System.Collections.Generic.Dictionary<string, string>? metadata,
            bool? store)
        {
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Input = input;
            this.Instructions = instructions;
            this.MaxOutputTokens = maxOutputTokens;
            this.Temperature = temperature;
            this.TopP = topP;
            this.Stream = stream;
            this.Tools = tools;
            this.ToolChoice = toolChoice;
            this.ParallelToolCalls = parallelToolCalls;
            this.Text = text;
            this.Reasoning = reasoning;
            this.Include = include;
            this.PromptCacheKey = promptCacheKey;
            this.FrequencyPenalty = frequencyPenalty;
            this.PresencePenalty = presencePenalty;
            this.TopLogprobs = topLogprobs;
            this.Truncation = truncation;
            this.Metadata = metadata;
            this.Store = store;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesCreateRequest" /> class.
        /// </summary>
        public ResponsesCreateRequest()
        {
        }

    }
}