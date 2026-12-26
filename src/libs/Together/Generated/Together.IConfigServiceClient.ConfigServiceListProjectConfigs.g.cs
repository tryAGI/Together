#nullable enable

namespace Together
{
    public partial interface IConfigServiceClient
    {
        /// <summary>
        /// List model configurations<br/>
        /// Lists production-ready configuration revisions compatible with a reference model. Specify the model with `referenceModel` or the deprecated `referenceModelId`; if both are supplied, they must identify the same model. Results include public configurations and configurations owned by the specified project.
        /// </summary>
        /// <param name="projectId">
        /// Project identifier.
        /// </param>
        /// <param name="referenceModelId">
        /// Deprecated. Use `referenceModel`. Reference model identifier filter; if both are set, they must agree.
        /// </param>
        /// <param name="referenceModel">
        /// Model resource-name filter using `projects/{projectId}/models/{modelId}`; alternative to `referenceModelId`. If both are set, they must agree.
        /// </param>
        /// <param name="limit">
        /// Maximum number of results to return.
        /// </param>
        /// <param name="after">
        /// Cursor from a previous list response.
        /// </param>
        /// <param name="channel">
        /// Release channel to list. `CONFIG_CHANNEL_STABLE` lists each Model Garden profile's pinned revision, plus the newest certified revision of configs the Garden never pins; the first page carries every pinned row on top of `limit`, so later pages may run short. When omitted, lists the newest certified revision of each config.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Together.ApiException"></exception>
        /// <remarks>
        /// from together import Together<br/>
        /// client = Together()<br/>
        /// identity = client.whoami()<br/>
        /// if identity.type != "project_api_key":<br/>
        ///     raise RuntimeError("TOGETHER_API_KEY must be a project API key")<br/>
        /// project_id = identity.project.id<br/>
        /// # Configurations are listed per model. A supported model's base_model is<br/>
        /// # the resource name to pass as reference_model.<br/>
        /// model = client.models.retrieve_supported("arch_abc123")<br/>
        /// configs = client.models.configs.list(<br/>
        ///     project_id=project_id,<br/>
        ///     reference_model=model.base_model,<br/>
        /// )<br/>
        /// for config in configs:<br/>
        ///     print(config.id, config.reference_model)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.DeListProjectConfigsResponse> ConfigServiceListProjectConfigsAsync(
            string projectId,
            string? referenceModelId = default,
            string? referenceModel = default,
            int? limit = default,
            string? after = default,
            global::Together.ConfigServiceListProjectConfigsChannel? channel = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List model configurations<br/>
        /// Lists production-ready configuration revisions compatible with a reference model. Specify the model with `referenceModel` or the deprecated `referenceModelId`; if both are supplied, they must identify the same model. Results include public configurations and configurations owned by the specified project.
        /// </summary>
        /// <param name="projectId">
        /// Project identifier.
        /// </param>
        /// <param name="referenceModelId">
        /// Deprecated. Use `referenceModel`. Reference model identifier filter; if both are set, they must agree.
        /// </param>
        /// <param name="referenceModel">
        /// Model resource-name filter using `projects/{projectId}/models/{modelId}`; alternative to `referenceModelId`. If both are set, they must agree.
        /// </param>
        /// <param name="limit">
        /// Maximum number of results to return.
        /// </param>
        /// <param name="after">
        /// Cursor from a previous list response.
        /// </param>
        /// <param name="channel">
        /// Release channel to list. `CONFIG_CHANNEL_STABLE` lists each Model Garden profile's pinned revision, plus the newest certified revision of configs the Garden never pins; the first page carries every pinned row on top of `limit`, so later pages may run short. When omitted, lists the newest certified revision of each config.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Together.ApiException"></exception>
        /// <remarks>
        /// from together import Together<br/>
        /// client = Together()<br/>
        /// identity = client.whoami()<br/>
        /// if identity.type != "project_api_key":<br/>
        ///     raise RuntimeError("TOGETHER_API_KEY must be a project API key")<br/>
        /// project_id = identity.project.id<br/>
        /// # Configurations are listed per model. A supported model's base_model is<br/>
        /// # the resource name to pass as reference_model.<br/>
        /// model = client.models.retrieve_supported("arch_abc123")<br/>
        /// configs = client.models.configs.list(<br/>
        ///     project_id=project_id,<br/>
        ///     reference_model=model.base_model,<br/>
        /// )<br/>
        /// for config in configs:<br/>
        ///     print(config.id, config.reference_model)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.AutoSDKHttpResponse<global::Together.DeListProjectConfigsResponse>> ConfigServiceListProjectConfigsAsResponseAsync(
            string projectId,
            string? referenceModelId = default,
            string? referenceModel = default,
            int? limit = default,
            string? after = default,
            global::Together.ConfigServiceListProjectConfigsChannel? channel = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}