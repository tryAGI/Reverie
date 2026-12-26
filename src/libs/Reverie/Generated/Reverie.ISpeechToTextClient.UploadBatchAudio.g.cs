#nullable enable

namespace Reverie
{
    public partial interface ISpeechToTextClient
    {
        /// <summary>
        /// Upload audio for batch transcription
        /// </summary>
        /// <param name="srcLang"></param>
        /// <param name="domain">
        /// Default Value: generic
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Reverie.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Reverie.BatchUploadResponse> UploadBatchAudioAsync(
            string srcLang,

            global::Reverie.TranscribeFileRequest request,
            string? domain = default,
            global::Reverie.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload audio for batch transcription
        /// </summary>
        /// <param name="srcLang"></param>
        /// <param name="domain">
        /// Default Value: generic
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Reverie.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Reverie.AutoSDKHttpResponse<global::Reverie.BatchUploadResponse>> UploadBatchAudioAsResponseAsync(
            string srcLang,

            global::Reverie.TranscribeFileRequest request,
            string? domain = default,
            global::Reverie.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload audio for batch transcription
        /// </summary>
        /// <param name="srcLang"></param>
        /// <param name="domain">
        /// Default Value: generic
        /// </param>
        /// <param name="audio"></param>
        /// <param name="audioname"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Reverie.BatchUploadResponse> UploadBatchAudioAsync(
            string srcLang,
            byte[] audio,
            string audioname,
            string? domain = default,
            global::Reverie.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload audio for batch transcription
        /// </summary>
        /// <param name="srcLang"></param>
        /// <param name="domain">
        /// Default Value: generic
        /// </param>
        /// <param name="audio">
        /// The stream to send as the multipart 'audio' file part.
        /// </param>
        /// <param name="audioname"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Reverie.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Reverie.BatchUploadResponse> UploadBatchAudioAsync(
            string srcLang,
            global::System.IO.Stream audio,
            string audioname,
            string? domain = default,
            global::Reverie.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload audio for batch transcription
        /// </summary>
        /// <param name="srcLang"></param>
        /// <param name="domain">
        /// Default Value: generic
        /// </param>
        /// <param name="audio">
        /// The stream to send as the multipart 'audio' file part.
        /// </param>
        /// <param name="audioname"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Reverie.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Reverie.AutoSDKHttpResponse<global::Reverie.BatchUploadResponse>> UploadBatchAudioAsResponseAsync(
            string srcLang,
            global::System.IO.Stream audio,
            string audioname,
            string? domain = default,
            global::Reverie.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload audio for batch transcription
        /// </summary>
        /// <param name="srcLang"></param>
        /// <param name="domain">
        /// Default Value: generic
        /// </param>
        /// <param name="audio">
        /// The memory to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioname"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Reverie.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Reverie.BatchUploadResponse> UploadBatchAudioAsync(
            string srcLang,
            global::System.ReadOnlyMemory<byte> audio,
            string audioname,
            string? domain = default,
            global::Reverie.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload audio for batch transcription
        /// </summary>
        /// <param name="srcLang"></param>
        /// <param name="domain">
        /// Default Value: generic
        /// </param>
        /// <param name="audio">
        /// The sequence to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioname"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Reverie.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Reverie.BatchUploadResponse> UploadBatchAudioAsync(
            string srcLang,
            global::System.Buffers.ReadOnlySequence<byte> audio,
            string audioname,
            string? domain = default,
            global::Reverie.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}