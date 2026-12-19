#nullable enable

namespace Together
{
    public partial interface IResponsesClient
    {
        /// <summary>
        /// Create response<br/>
        /// Create a model response using the OpenAI Responses API format, supporting streaming, function calling, custom tools, client-side `tool_search`, structured outputs, and reasoning.<br/>
        /// Requests are **stateless**: Together does not persist responses or conversation state, so pass the full conversation history in `input` on every turn.<br/>
        /// For dedicated model inference, send requests to `https://api-inference.together.ai/v1/responses` with your endpoint string as `model`.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Together.ApiException"></exception>
        /// <remarks>
        /// curl -X POST "https://api.together.ai/v1/responses" \<br/>
        ///      -H "Authorization: Bearer $TOGETHER_API_KEY" \<br/>
        ///      -H "Content-Type: application/json" \<br/>
        ///      -d '{<br/>
        ///        "model": "zai-org/GLM-5.3",<br/>
        ///        "input": "Explain what a mixture-of-experts model is in two sentences."<br/>
        ///      }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.ResponsesObject> ResponsesAsync(

            global::Together.ResponsesCreateRequest request,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create response<br/>
        /// Create a model response using the OpenAI Responses API format, supporting streaming, function calling, custom tools, client-side `tool_search`, structured outputs, and reasoning.<br/>
        /// Requests are **stateless**: Together does not persist responses or conversation state, so pass the full conversation history in `input` on every turn.<br/>
        /// For dedicated model inference, send requests to `https://api-inference.together.ai/v1/responses` with your endpoint string as `model`.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Together.ApiException"></exception>
        /// <remarks>
        /// curl -X POST "https://api.together.ai/v1/responses" \<br/>
        ///      -H "Authorization: Bearer $TOGETHER_API_KEY" \<br/>
        ///      -H "Content-Type: application/json" \<br/>
        ///      -d '{<br/>
        ///        "model": "zai-org/GLM-5.3",<br/>
        ///        "input": "Explain what a mixture-of-experts model is in two sentences."<br/>
        ///      }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.AutoSDKHttpResponse<global::Together.ResponsesObject>> ResponsesAsResponseAsync(

            global::Together.ResponsesCreateRequest request,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create response<br/>
        /// Create a model response using the OpenAI Responses API format, supporting streaming, function calling, custom tools, client-side `tool_search`, structured outputs, and reasoning.<br/>
        /// Requests are **stateless**: Together does not persist responses or conversation state, so pass the full conversation history in `input` on every turn.<br/>
        /// For dedicated model inference, send requests to `https://api-inference.together.ai/v1/responses` with your endpoint string as `model`.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Together.ResponsesObject> ResponsesAsync(
            string model,
            global::Together.OneOf<string, global::System.Collections.Generic.IList<global::Together.ResponsesInputItem>> input,
            string? instructions = default,
            int? maxOutputTokens = default,
            float? temperature = default,
            float? topP = default,
            global::System.Collections.Generic.IList<global::Together.ResponsesTool>? tools = default,
            global::Together.ResponsesToolChoice? toolChoice = default,
            bool? parallelToolCalls = default,
            global::Together.ResponsesTextConfig? text = default,
            global::Together.ResponsesReasoningConfig? reasoning = default,
            global::System.Collections.Generic.IList<global::Together.ResponsesCreateRequestIncludeItem>? include = default,
            string? promptCacheKey = default,
            float? frequencyPenalty = default,
            float? presencePenalty = default,
            int? topLogprobs = default,
            global::Together.ResponsesCreateRequestTruncation? truncation = default,
            global::System.Collections.Generic.Dictionary<string, string>? metadata = default,
            bool? store = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}