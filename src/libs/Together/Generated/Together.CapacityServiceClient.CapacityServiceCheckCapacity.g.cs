
#nullable enable

namespace Together
{
    public partial class CapacityServiceClient
    {


        private static readonly global::Together.EndPointSecurityRequirement s_CapacityServiceCheckCapacitySecurityRequirement0 =
            new global::Together.EndPointSecurityRequirement
            {
                Authorizations = new global::Together.EndPointAuthorizationRequirement[]
                {                    new global::Together.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "BearerAuth",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::Together.EndPointSecurityRequirement[] s_CapacityServiceCheckCapacitySecurityRequirements =
            new global::Together.EndPointSecurityRequirement[]
            {                s_CapacityServiceCheckCapacitySecurityRequirement0,
            };
        partial void PrepareCapacityServiceCheckCapacityArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string projectId,
            ref string? region,
            ref string? instanceType,
            ref int? numGpus,
            ref int? sharedVolumeSizeGib,
            ref string? capacityPoolId,
            ref global::System.DateTime? provisionAt,
            ref global::System.DateTime? decommissionAt,
            ref int? durationDays,
            ref string? instanceClusterId);
        partial void PrepareCapacityServiceCheckCapacityRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string projectId,
            string? region,
            string? instanceType,
            int? numGpus,
            int? sharedVolumeSizeGib,
            string? capacityPoolId,
            global::System.DateTime? provisionAt,
            global::System.DateTime? decommissionAt,
            int? durationDays,
            string? instanceClusterId);
        partial void ProcessCapacityServiceCheckCapacityResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessCapacityServiceCheckCapacityResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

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
        public async global::System.Threading.Tasks.Task<global::Together.GPUClusterCapacity> CapacityServiceCheckCapacityAsync(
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
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await CapacityServiceCheckCapacityAsResponseAsync(
                projectId: projectId,
                region: region,
                instanceType: instanceType,
                numGpus: numGpus,
                sharedVolumeSizeGib: sharedVolumeSizeGib,
                capacityPoolId: capacityPoolId,
                provisionAt: provisionAt,
                decommissionAt: decommissionAt,
                durationDays: durationDays,
                instanceClusterId: instanceClusterId,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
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
        public async global::System.Threading.Tasks.Task<global::Together.AutoSDKHttpResponse<global::Together.GPUClusterCapacity>> CapacityServiceCheckCapacityAsResponseAsync(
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
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareCapacityServiceCheckCapacityArguments(
                httpClient: HttpClient,
                projectId: ref projectId,
                region: ref region,
                instanceType: ref instanceType,
                numGpus: ref numGpus,
                sharedVolumeSizeGib: ref sharedVolumeSizeGib,
                capacityPoolId: ref capacityPoolId,
                provisionAt: ref provisionAt,
                decommissionAt: ref decommissionAt,
                durationDays: ref durationDays,
                instanceClusterId: ref instanceClusterId);


            var __authorizations = global::Together.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_CapacityServiceCheckCapacitySecurityRequirements,
                operationName: "CapacityServiceCheckCapacityAsync");

            using var __timeoutCancellationTokenSource = global::Together.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::Together.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::Together.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::Together.PathBuilder(
                                path: "/v1/compute/clusters/capacity/check",
                                baseUri: HttpClient.BaseAddress ?? new global::System.Uri("https://api.together.ai/", global::System.UriKind.RelativeOrAbsolute));
                            __pathBuilder
                                .AddRequiredParameter("project_id", projectId)
                                .AddOptionalParameter("region", region)
                                .AddOptionalParameter("instance_type", instanceType)
                                .AddOptionalParameter("num_gpus", numGpus?.ToString())
                                .AddOptionalParameter("shared_volume_size_gib", sharedVolumeSizeGib?.ToString())
                                .AddOptionalParameter("capacity_pool_id", capacityPoolId)
                                .AddOptionalParameter("provision_at", provisionAt?.ToString("yyyy-MM-ddTHH:mm:ssZ"))
                                .AddOptionalParameter("decommission_at", decommissionAt?.ToString("yyyy-MM-ddTHH:mm:ssZ"))
                                .AddOptionalParameter("duration_days", durationDays?.ToString())
                                .AddOptionalParameter("instance_cluster_id", instanceClusterId)
                                ;
                            var __path = __pathBuilder.ToString();
                __path = global::Together.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Get,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }
                global::Together.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareCapacityServiceCheckCapacityRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    projectId: projectId,
                    region: region,
                    instanceType: instanceType,
                    numGpus: numGpus,
                    sharedVolumeSizeGib: sharedVolumeSizeGib,
                    capacityPoolId: capacityPoolId,
                    provisionAt: provisionAt,
                    decommissionAt: decommissionAt,
                    durationDays: durationDays,
                    instanceClusterId: instanceClusterId);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::Together.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::Together.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CapacityServiceCheckCapacity",
                                methodName: "CapacityServiceCheckCapacityAsync",
                                pathTemplate: "\"/v1/compute/clusters/capacity/check\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::Together.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::Together.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::Together.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Together.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CapacityServiceCheckCapacity",
                                methodName: "CapacityServiceCheckCapacityAsync",
                                pathTemplate: "\"/v1/compute/clusters/capacity/check\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Together.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::Together.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::Together.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::Together.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::Together.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Together.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CapacityServiceCheckCapacity",
                                methodName: "CapacityServiceCheckCapacityAsync",
                                pathTemplate: "\"/v1/compute/clusters/capacity/check\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Together.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessCapacityServiceCheckCapacityResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Together.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Together.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CapacityServiceCheckCapacity",
                                methodName: "CapacityServiceCheckCapacityAsync",
                                pathTemplate: "\"/v1/compute/clusters/capacity/check\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::Together.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Together.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CapacityServiceCheckCapacity",
                                methodName: "CapacityServiceCheckCapacityAsync",
                                pathTemplate: "\"/v1/compute/clusters/capacity/check\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessCapacityServiceCheckCapacityResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Together.GPUClusterCapacity.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Together.AutoSDKHttpResponse<global::Together.GPUClusterCapacity>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Together.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::Together.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::Together.GPUClusterCapacity.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Together.AutoSDKHttpResponse<global::Together.GPUClusterCapacity>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Together.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::Together.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
    }
}