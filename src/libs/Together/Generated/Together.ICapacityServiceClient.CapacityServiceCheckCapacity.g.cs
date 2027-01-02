#nullable enable

namespace Together
{
    public partial interface ICapacityServiceClient
    {
        /// <summary>
        /// Check GPU cluster capacity<br/>
        /// Check whether a GPU cluster of a given size fits on available capacity before you create or resize it.<br/>
        /// Omit `region` or `instance_type` to check across all of them.
        /// </summary>
        /// <param name="projectId">
        /// ID of the project the cluster belongs to. Capacity pools reserved for the project's organization count toward the result.
        /// </param>
        /// <param name="region">
        /// Region to check, from the `name` field of `client.clusters.list_regions()`. Omit to check all regions.
        /// </param>
        /// <param name="instanceType">
        /// GPU type to check, from the `supported_instance_types` field of `client.clusters.list_regions()`, for example `H100_SXM`. Omit to check all GPU types.
        /// </param>
        /// <param name="numGpus">
        /// Number of GPUs the cluster needs.
        /// </param>
        /// <param name="sharedVolumeSizeGib">
        /// Shared storage the cluster needs, in GiB.
        /// </param>
        /// <param name="capacityPoolId">
        /// Limit the check to this capacity pool.
        /// </param>
        /// <param name="provisionAt">
        /// Start of the reservation window, in RFC 3339 format.
        /// </param>
        /// <param name="decommissionAt">
        /// End of the reservation window, in RFC 3339 format. When neither this nor `duration_days` is set, the window is open-ended and the check reports the least capacity available at any point after `provision_at`.
        /// </param>
        /// <param name="durationDays">
        /// Length of the reservation in days, counted from `provision_at`, or from now when `provision_at` is omitted. Can't be combined with `decommission_at`.
        /// </param>
        /// <param name="instanceClusterId">
        /// ID of an existing cluster you plan to scale up. Set it when checking capacity for a resize.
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
        /// # The SDK has no dedicated method for this endpoint yet, so call it with<br/>
        /// # the client's generic GET helper.<br/>
        /// capacity = client.get(<br/>
        ///     "/v1/compute/clusters/capacity/check",<br/>
        ///     cast_to=object,<br/>
        ///     options={<br/>
        ///         "params": {<br/>
        ///             "project_id": identity.project.id,<br/>
        ///             "region": "us-central-8",<br/>
        ///             "instance_type": "H100_SXM",<br/>
        ///             "num_gpus": 8,<br/>
        ///         }<br/>
        ///     },<br/>
        /// )<br/>
        /// print(capacity)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.GPUClusterCapacity> CapacityServiceCheckCapacityAsync(
            string projectId,
            string? region = default,
            string? instanceType = default,
            int? numGpus = default,
            int? sharedVolumeSizeGib = default,
            string? capacityPoolId = default,
            global::System.DateTime? provisionAt = default,
            global::System.DateTime? decommissionAt = default,
            int? durationDays = default,
            string? instanceClusterId = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Check GPU cluster capacity<br/>
        /// Check whether a GPU cluster of a given size fits on available capacity before you create or resize it.<br/>
        /// Omit `region` or `instance_type` to check across all of them.
        /// </summary>
        /// <param name="projectId">
        /// ID of the project the cluster belongs to. Capacity pools reserved for the project's organization count toward the result.
        /// </param>
        /// <param name="region">
        /// Region to check, from the `name` field of `client.clusters.list_regions()`. Omit to check all regions.
        /// </param>
        /// <param name="instanceType">
        /// GPU type to check, from the `supported_instance_types` field of `client.clusters.list_regions()`, for example `H100_SXM`. Omit to check all GPU types.
        /// </param>
        /// <param name="numGpus">
        /// Number of GPUs the cluster needs.
        /// </param>
        /// <param name="sharedVolumeSizeGib">
        /// Shared storage the cluster needs, in GiB.
        /// </param>
        /// <param name="capacityPoolId">
        /// Limit the check to this capacity pool.
        /// </param>
        /// <param name="provisionAt">
        /// Start of the reservation window, in RFC 3339 format.
        /// </param>
        /// <param name="decommissionAt">
        /// End of the reservation window, in RFC 3339 format. When neither this nor `duration_days` is set, the window is open-ended and the check reports the least capacity available at any point after `provision_at`.
        /// </param>
        /// <param name="durationDays">
        /// Length of the reservation in days, counted from `provision_at`, or from now when `provision_at` is omitted. Can't be combined with `decommission_at`.
        /// </param>
        /// <param name="instanceClusterId">
        /// ID of an existing cluster you plan to scale up. Set it when checking capacity for a resize.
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
        /// # The SDK has no dedicated method for this endpoint yet, so call it with<br/>
        /// # the client's generic GET helper.<br/>
        /// capacity = client.get(<br/>
        ///     "/v1/compute/clusters/capacity/check",<br/>
        ///     cast_to=object,<br/>
        ///     options={<br/>
        ///         "params": {<br/>
        ///             "project_id": identity.project.id,<br/>
        ///             "region": "us-central-8",<br/>
        ///             "instance_type": "H100_SXM",<br/>
        ///             "num_gpus": 8,<br/>
        ///         }<br/>
        ///     },<br/>
        /// )<br/>
        /// print(capacity)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.AutoSDKHttpResponse<global::Together.GPUClusterCapacity>> CapacityServiceCheckCapacityAsResponseAsync(
            string projectId,
            string? region = default,
            string? instanceType = default,
            int? numGpus = default,
            int? sharedVolumeSizeGib = default,
            string? capacityPoolId = default,
            global::System.DateTime? provisionAt = default,
            global::System.DateTime? decommissionAt = default,
            int? durationDays = default,
            string? instanceClusterId = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}