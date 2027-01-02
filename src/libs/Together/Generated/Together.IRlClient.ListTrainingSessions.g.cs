#nullable enable

namespace Together
{
    public partial interface IRlClient
    {
        /// <summary>
        /// List training sessions<br/>
        /// Lists all training sessions.
        /// </summary>
        /// <param name="status">
        /// Status filters. When omitted, sessions in any status are returned.
        /// </param>
        /// <param name="limit">
        /// Maximum number of sessions to return (1-100)<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="after">
        /// Cursor for pagination (ID of the last session from the previous page)
        /// </param>
        /// <param name="modelResourcesId">
        /// Filter sessions by the model resource they are attached to
        /// </param>
        /// <param name="createdBy">
        /// Filter sessions in the current project by the creator ID. Pass "me" to show sessions you created.
        /// </param>
        /// <param name="orderBy">
        /// Order of the returned sessions: a field name, `created_at` or `updated_at`, optionally followed by ` asc` or ` desc`. A field without a direction sorts ascending. When omitted, the newest created sessions come first. Paging with `after` under `updated_at` is best-effort, since a session updated while you page can move to another page.<br/>
        /// Example: updated_at desc
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Together.ApiException"></exception>
        /// <remarks>
        /// from together import Together<br/>
        /// client = Together()<br/>
        /// sessions = client.post_training.sessions.list(<br/>
        ///     model_resources_id="&lt;MODEL_RESOURCES_ID&gt;",<br/>
        /// )<br/>
        /// for session in sessions.data or []:<br/>
        ///     print(session.id, session.status)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.RlTrainingSessionsListResponse> ListTrainingSessionsAsync(
            global::System.Collections.Generic.IList<global::Together.ListTrainingSessionsStatu>? status = default,
            int? limit = default,
            string? after = default,
            string? modelResourcesId = default,
            string? createdBy = default,
            global::Together.ListTrainingSessionsOrderBy? orderBy = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List training sessions<br/>
        /// Lists all training sessions.
        /// </summary>
        /// <param name="status">
        /// Status filters. When omitted, sessions in any status are returned.
        /// </param>
        /// <param name="limit">
        /// Maximum number of sessions to return (1-100)<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="after">
        /// Cursor for pagination (ID of the last session from the previous page)
        /// </param>
        /// <param name="modelResourcesId">
        /// Filter sessions by the model resource they are attached to
        /// </param>
        /// <param name="createdBy">
        /// Filter sessions in the current project by the creator ID. Pass "me" to show sessions you created.
        /// </param>
        /// <param name="orderBy">
        /// Order of the returned sessions: a field name, `created_at` or `updated_at`, optionally followed by ` asc` or ` desc`. A field without a direction sorts ascending. When omitted, the newest created sessions come first. Paging with `after` under `updated_at` is best-effort, since a session updated while you page can move to another page.<br/>
        /// Example: updated_at desc
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Together.ApiException"></exception>
        /// <remarks>
        /// from together import Together<br/>
        /// client = Together()<br/>
        /// sessions = client.post_training.sessions.list(<br/>
        ///     model_resources_id="&lt;MODEL_RESOURCES_ID&gt;",<br/>
        /// )<br/>
        /// for session in sessions.data or []:<br/>
        ///     print(session.id, session.status)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.AutoSDKHttpResponse<global::Together.RlTrainingSessionsListResponse>> ListTrainingSessionsAsResponseAsync(
            global::System.Collections.Generic.IList<global::Together.ListTrainingSessionsStatu>? status = default,
            int? limit = default,
            string? after = default,
            string? modelResourcesId = default,
            string? createdBy = default,
            global::Together.ListTrainingSessionsOrderBy? orderBy = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}