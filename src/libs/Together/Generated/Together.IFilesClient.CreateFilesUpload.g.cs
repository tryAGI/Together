#nullable enable

namespace Together
{
    public partial interface IFilesClient
    {
        /// <summary>
        /// Upload a file<br/>
        /// Upload a file with specified purpose, file name, and file type.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Together.ApiException"></exception>
        /// <remarks>
        /// from together import Together<br/>
        /// import os<br/>
        /// client = Together(<br/>
        ///     api_key=os.environ.get("TOGETHER_API_KEY"),<br/>
        /// )<br/>
        /// current_dir = os.path.dirname(os.path.abspath(__file__))<br/>
        /// file_path = os.path.join(current_dir, "data.jsonl")<br/>
        /// file = client.files.upload(file=file_path)<br/>
        /// print(file.id)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.FileResponse> CreateFilesUploadAsync(

            global::Together.CreateFilesUploadRequest request,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload a file<br/>
        /// Upload a file with specified purpose, file name, and file type.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Together.ApiException"></exception>
        /// <remarks>
        /// from together import Together<br/>
        /// import os<br/>
        /// client = Together(<br/>
        ///     api_key=os.environ.get("TOGETHER_API_KEY"),<br/>
        /// )<br/>
        /// current_dir = os.path.dirname(os.path.abspath(__file__))<br/>
        /// file_path = os.path.join(current_dir, "data.jsonl")<br/>
        /// file = client.files.upload(file=file_path)<br/>
        /// print(file.id)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.AutoSDKHttpResponse<global::Together.FileResponse>> CreateFilesUploadAsResponseAsync(

            global::Together.CreateFilesUploadRequest request,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload a file<br/>
        /// Upload a file with specified purpose, file name, and file type.
        /// </summary>
        /// <param name="purpose">
        /// The purpose of the file<br/>
        /// Example: fine-tune
        /// </param>
        /// <param name="fileName">
        /// The name of the file being uploaded. Must be valid UTF-8, must not contain null characters, and must not exceed 128 bytes.<br/>
        /// Example: dataset.csv
        /// </param>
        /// <param name="fileType">
        /// The type of the file<br/>
        /// Default Value: jsonl<br/>
        /// Example: jsonl
        /// </param>
        /// <param name="file">
        /// The content of the file being uploaded
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Together.FileResponse> CreateFilesUploadAsync(
            global::Together.FilePurpose purpose,
            string fileName,
            byte[] file,
            global::Together.FileType? fileType = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload a file<br/>
        /// Upload a file with specified purpose, file name, and file type.
        /// </summary>
        /// <param name="purpose">
        /// The purpose of the file<br/>
        /// Example: fine-tune
        /// </param>
        /// <param name="fileName">
        /// The name of the file being uploaded. Must be valid UTF-8, must not contain null characters, and must not exceed 128 bytes.<br/>
        /// Example: dataset.csv
        /// </param>
        /// <param name="fileType">
        /// The type of the file<br/>
        /// Default Value: jsonl<br/>
        /// Example: jsonl
        /// </param>
        /// <param name="file">
        /// The content of the file being uploaded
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
        /// current_dir = os.path.dirname(os.path.abspath(__file__))<br/>
        /// file_path = os.path.join(current_dir, "data.jsonl")<br/>
        /// file = client.files.upload(file=file_path)<br/>
        /// print(file.id)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.FileResponse> CreateFilesUploadAsync(
            global::Together.FilePurpose purpose,
            string fileName,
            global::System.IO.Stream file,
            global::Together.FileType? fileType = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload a file<br/>
        /// Upload a file with specified purpose, file name, and file type.
        /// </summary>
        /// <param name="purpose">
        /// The purpose of the file<br/>
        /// Example: fine-tune
        /// </param>
        /// <param name="fileName">
        /// The name of the file being uploaded. Must be valid UTF-8, must not contain null characters, and must not exceed 128 bytes.<br/>
        /// Example: dataset.csv
        /// </param>
        /// <param name="fileType">
        /// The type of the file<br/>
        /// Default Value: jsonl<br/>
        /// Example: jsonl
        /// </param>
        /// <param name="file">
        /// The content of the file being uploaded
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
        /// current_dir = os.path.dirname(os.path.abspath(__file__))<br/>
        /// file_path = os.path.join(current_dir, "data.jsonl")<br/>
        /// file = client.files.upload(file=file_path)<br/>
        /// print(file.id)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.AutoSDKHttpResponse<global::Together.FileResponse>> CreateFilesUploadAsResponseAsync(
            global::Together.FilePurpose purpose,
            string fileName,
            global::System.IO.Stream file,
            global::Together.FileType? fileType = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload a file<br/>
        /// Upload a file with specified purpose, file name, and file type.
        /// </summary>
        /// <param name="purpose">
        /// The purpose of the file<br/>
        /// Example: fine-tune
        /// </param>
        /// <param name="fileName">
        /// The name of the file being uploaded. Must be valid UTF-8, must not contain null characters, and must not exceed 128 bytes.<br/>
        /// Example: dataset.csv
        /// </param>
        /// <param name="fileType">
        /// The type of the file<br/>
        /// Default Value: jsonl<br/>
        /// Example: jsonl
        /// </param>
        /// <param name="file">
        /// The memory to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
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
        /// current_dir = os.path.dirname(os.path.abspath(__file__))<br/>
        /// file_path = os.path.join(current_dir, "data.jsonl")<br/>
        /// file = client.files.upload(file=file_path)<br/>
        /// print(file.id)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.FileResponse> CreateFilesUploadAsync(
            global::Together.FilePurpose purpose,
            string fileName,
            global::System.ReadOnlyMemory<byte> file,
            global::Together.FileType? fileType = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload a file<br/>
        /// Upload a file with specified purpose, file name, and file type.
        /// </summary>
        /// <param name="purpose">
        /// The purpose of the file<br/>
        /// Example: fine-tune
        /// </param>
        /// <param name="fileName">
        /// The name of the file being uploaded. Must be valid UTF-8, must not contain null characters, and must not exceed 128 bytes.<br/>
        /// Example: dataset.csv
        /// </param>
        /// <param name="fileType">
        /// The type of the file<br/>
        /// Default Value: jsonl<br/>
        /// Example: jsonl
        /// </param>
        /// <param name="file">
        /// The sequence to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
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
        /// current_dir = os.path.dirname(os.path.abspath(__file__))<br/>
        /// file_path = os.path.join(current_dir, "data.jsonl")<br/>
        /// file = client.files.upload(file=file_path)<br/>
        /// print(file.id)
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Together.FileResponse> CreateFilesUploadAsync(
            global::Together.FilePurpose purpose,
            string fileName,
            global::System.Buffers.ReadOnlySequence<byte> file,
            global::Together.FileType? fileType = default,
            global::Together.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}