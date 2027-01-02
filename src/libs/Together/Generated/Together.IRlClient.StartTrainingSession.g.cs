#nullable enable

namespace Together
{
    public partial interface IRlClient
    {
        /// <summary>
        /// Create training session<br/>
        /// Creates a training session and returns its details.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Together.ApiException"></exception>
        /// <remarks>
        /// from together import Together<br/>
        /// client = Together()<br/>
        /// session = client.post_training.sessions.create(<br/>
        ///     model_resources_id="&lt;MODEL_RESOURCES_ID&gt;",<br/>
        ///     display_name="grpo-math",<br/>
        ///     lora_config={"rank": 32},<br/>
        /// )<br/>
        /// print(session.id, session.status)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.RlTrainingSession> StartTrainingSessionAsync(

            global::Together.RlStartTrainingSessionRequest request,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create training session<br/>
        /// Creates a training session and returns its details.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Together.ApiException"></exception>
        /// <remarks>
        /// from together import Together<br/>
        /// client = Together()<br/>
        /// session = client.post_training.sessions.create(<br/>
        ///     model_resources_id="&lt;MODEL_RESOURCES_ID&gt;",<br/>
        ///     display_name="grpo-math",<br/>
        ///     lora_config={"rank": 32},<br/>
        /// )<br/>
        /// print(session.id, session.status)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.AutoSDKHttpResponse<global::Together.RlTrainingSession>> StartTrainingSessionAsResponseAsync(

            global::Together.RlStartTrainingSessionRequest request,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create training session<br/>
        /// Creates a training session and returns its details.
        /// </summary>
        /// <param name="resumeFromCheckpointId">
        /// Checkpoint ID to resume from. LoRA training checkpoints may resume on another model resource with compatible base-model weights. Full-weight training checkpoints require the original base model. Required for generator-only resources, which accept inference checkpoints only.<br/>
        /// Example: 123e4567-e89b-12d3-a456-426614174000
        /// </param>
        /// <param name="loraConfig">
        /// LoRA adapter configuration for the session. Omit for generator-only resources, which use the checkpoint's LoRA settings.
        /// </param>
        /// <param name="modelResourcesId">
        /// ID of the model resource to use for this training session.<br/>
        /// Example: 123e4567-e89b-12d3-a456-426614174000
        /// </param>
        /// <param name="displayName">
        /// Optional display name used to identify the training session<br/>
        /// Example: gsm8k-experiment-2
        /// </param>
        /// <param name="metadata">
        /// Optional auxiliary metadata to associate with the training session
        /// </param>
        /// <param name="loadOptimizer">
        /// Whether to restore optimizer state and step from a training checkpoint. Omitted or true restores them; false loads weights only with a fresh optimizer and step 0. Not valid for inference checkpoints, which have no optimizer state.<br/>
        /// Example: true
        /// </param>
        /// <param name="resumeFromCheckpointRef">
        /// LoRA adapter in this project's model registry to start the session from, such as the adapter of a LoRA fine-tuning job: `together://&lt;adapter_object_id&gt;` or `together://&lt;adapter_object_id&gt;@&lt;adapter_object_revision_id&gt;`. The session takes the adapter's rank and alpha, and starts at step 0 with a fresh optimizer. The adapter must be trained on the resource's base model, which must accept adapters, and the resource must be a LoRA resource with a trainer. Mutually exclusive with `resume_from_checkpoint_id`.<br/>
        /// Example: together://ml_A1b2C3d4E5f6G7h8I9j0K@rv_A1b2C3d4E5f6G7h8I9j0K
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Together.RlTrainingSession> StartTrainingSessionAsync(
            string modelResourcesId,
            string? resumeFromCheckpointId = default,
            global::Together.RlLoraConfig? loraConfig = default,
            string? displayName = default,
            global::Together.RlTrainingSessionMetadata? metadata = default,
            bool? loadOptimizer = default,
            string? resumeFromCheckpointRef = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}