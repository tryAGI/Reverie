#nullable enable

namespace Reverie
{
    public partial interface ITextToSpeechClient
    {
        /// <summary>
        /// Synthesize text to speech<br/>
        /// Routed to `POST /` with `REV-APPNAME: tts`.
        /// </summary>
        /// <param name="speaker"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Reverie.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> TextToSpeechAsync(
            string speaker,

            global::Reverie.TextToSpeechRequest request,
            global::Reverie.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Synthesize text to speech<br/>
        /// Routed to `POST /` with `REV-APPNAME: tts`.
        /// </summary>
        /// <param name="speaker"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Reverie.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> TextToSpeechAsStreamAsync(
            string speaker,

            global::Reverie.TextToSpeechRequest request,
            global::Reverie.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Synthesize text to speech<br/>
        /// Routed to `POST /` with `REV-APPNAME: tts`.
        /// </summary>
        /// <param name="speaker"></param>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Reverie.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Reverie.AutoSDKHttpResponse<global::System.IO.Stream>> TextToSpeechAsStreamAsResponseAsync(
            string speaker,

            global::Reverie.TextToSpeechRequest request,
            global::Reverie.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Synthesize text to speech<br/>
        /// Routed to `POST /` with `REV-APPNAME: tts`.
        /// </summary>
        /// <param name="speaker"></param>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::Reverie.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> TextToSpeechWriteToAsync(
            string speaker,

            global::Reverie.TextToSpeechRequest request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::Reverie.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Synthesize text to speech<br/>
        /// Routed to `POST /` with `REV-APPNAME: tts`.
        /// </summary>
        /// <param name="speaker"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Reverie.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Reverie.AutoSDKHttpResponse<byte[]>> TextToSpeechAsResponseAsync(
            string speaker,

            global::Reverie.TextToSpeechRequest request,
            global::Reverie.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Synthesize text to speech<br/>
        /// Routed to `POST /` with `REV-APPNAME: tts`.
        /// </summary>
        /// <param name="speaker"></param>
        /// <param name="text"></param>
        /// <param name="ssml"></param>
        /// <param name="speed"></param>
        /// <param name="pitch"></param>
        /// <param name="sampleRate"></param>
        /// <param name="format"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> TextToSpeechAsync(
            string speaker,
            global::Reverie.OneOf<string, global::System.Collections.Generic.IList<string>>? text = default,
            global::Reverie.OneOf<string, global::System.Collections.Generic.IList<string>>? ssml = default,
            float? speed = default,
            float? pitch = default,
            int? sampleRate = default,
            global::Reverie.TextToSpeechRequestFormat? format = default,
            global::Reverie.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}