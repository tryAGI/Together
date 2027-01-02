#nullable enable

namespace Together
{
    public partial interface IFilesClient
    {
        /// <summary>
        /// List all files<br/>
        /// List the metadata for all uploaded data files.
        /// </summary>
        /// <param name="includeDeleted">
        /// Whether to include deleted files in the list. Deleted files have `deleted_at` and `deletion_reason` set.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Together.ApiException"></exception>
        /// <remarks>
        /// from together import Together<br/>
        /// import os<br/>
        /// client = Together(<br/>
        ///     api_key=os.environ.get("TOGETHER_API_KEY"),<br/>
        /// )<br/>
        /// response = client.files.list()<br/>
        /// for file in response.data:<br/>
        ///     print(file.id)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.FileList> GetFilesAsync(
            bool? includeDeleted = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List all files<br/>
        /// List the metadata for all uploaded data files.
        /// </summary>
        /// <param name="includeDeleted">
        /// Whether to include deleted files in the list. Deleted files have `deleted_at` and `deletion_reason` set.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Together.ApiException"></exception>
        /// <remarks>
        /// from together import Together<br/>
        /// import os<br/>
        /// client = Together(<br/>
        ///     api_key=os.environ.get("TOGETHER_API_KEY"),<br/>
        /// )<br/>
        /// response = client.files.list()<br/>
        /// for file in response.data:<br/>
        ///     print(file.id)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.AutoSDKHttpResponse<global::Together.FileList>> GetFilesAsResponseAsync(
            bool? includeDeleted = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}