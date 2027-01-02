
#nullable enable

namespace Together
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RlStartTrainingSessionRequest
    {
        /// <summary>
        /// Checkpoint ID to resume from. LoRA training checkpoints may resume on another model resource with compatible base-model weights. Full-weight training checkpoints require the original base model. Required for generator-only resources, which accept inference checkpoints only.<br/>
        /// Example: 123e4567-e89b-12d3-a456-426614174000
        /// </summary>
        /// <example>123e4567-e89b-12d3-a456-426614174000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("resume_from_checkpoint_id")]
        public string? ResumeFromCheckpointId { get; set; }

        /// <summary>
        /// LoRA adapter configuration for the session. Omit for generator-only resources, which use the checkpoint's LoRA settings.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lora_config")]
        public global::Together.RlLoraConfig? LoraConfig { get; set; }

        /// <summary>
        /// ID of the model resource to use for this training session.<br/>
        /// Example: 123e4567-e89b-12d3-a456-426614174000
        /// </summary>
        /// <example>123e4567-e89b-12d3-a456-426614174000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_resources_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ModelResourcesId { get; set; }

        /// <summary>
        /// Optional display name used to identify the training session<br/>
        /// Example: gsm8k-experiment-2
        /// </summary>
        /// <example>gsm8k-experiment-2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// Optional auxiliary metadata to associate with the training session
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::Together.RlTrainingSessionMetadata? Metadata { get; set; }

        /// <summary>
        /// Whether to restore optimizer state and step from a training checkpoint. Omitted or true restores them; false loads weights only with a fresh optimizer and step 0. Not valid for inference checkpoints, which have no optimizer state.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("load_optimizer")]
        public bool? LoadOptimizer { get; set; }

        /// <summary>
        /// LoRA adapter in this project's model registry to start the session from, such as the adapter of a LoRA fine-tuning job: `together://&lt;adapter_object_id&gt;` or `together://&lt;adapter_object_id&gt;@&lt;adapter_object_revision_id&gt;`. The session takes the adapter's rank and alpha, and starts at step 0 with a fresh optimizer. The adapter must be trained on the resource's base model, which must accept adapters, and the resource must be a LoRA resource with a trainer. Mutually exclusive with `resume_from_checkpoint_id`.<br/>
        /// Example: together://ml_A1b2C3d4E5f6G7h8I9j0K@rv_A1b2C3d4E5f6G7h8I9j0K
        /// </summary>
        /// <example>together://ml_A1b2C3d4E5f6G7h8I9j0K@rv_A1b2C3d4E5f6G7h8I9j0K</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("resume_from_checkpoint_ref")]
        public string? ResumeFromCheckpointRef { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RlStartTrainingSessionRequest" /> class.
        /// </summary>
        /// <param name="modelResourcesId">
        /// ID of the model resource to use for this training session.<br/>
        /// Example: 123e4567-e89b-12d3-a456-426614174000
        /// </param>
        /// <param name="resumeFromCheckpointId">
        /// Checkpoint ID to resume from. LoRA training checkpoints may resume on another model resource with compatible base-model weights. Full-weight training checkpoints require the original base model. Required for generator-only resources, which accept inference checkpoints only.<br/>
        /// Example: 123e4567-e89b-12d3-a456-426614174000
        /// </param>
        /// <param name="loraConfig">
        /// LoRA adapter configuration for the session. Omit for generator-only resources, which use the checkpoint's LoRA settings.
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RlStartTrainingSessionRequest(
            string modelResourcesId,
            string? resumeFromCheckpointId,
            global::Together.RlLoraConfig? loraConfig,
            string? displayName,
            global::Together.RlTrainingSessionMetadata? metadata,
            bool? loadOptimizer,
            string? resumeFromCheckpointRef)
        {
            this.ResumeFromCheckpointId = resumeFromCheckpointId;
            this.LoraConfig = loraConfig;
            this.ModelResourcesId = modelResourcesId ?? throw new global::System.ArgumentNullException(nameof(modelResourcesId));
            this.DisplayName = displayName;
            this.Metadata = metadata;
            this.LoadOptimizer = loadOptimizer;
            this.ResumeFromCheckpointRef = resumeFromCheckpointRef;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RlStartTrainingSessionRequest" /> class.
        /// </summary>
        public RlStartTrainingSessionRequest()
        {
        }

    }
}