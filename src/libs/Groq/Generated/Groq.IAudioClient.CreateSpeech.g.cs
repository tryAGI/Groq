#nullable enable

namespace Groq
{
    public partial interface IAudioClient
    {
        /// <summary>
        /// Generates audio from the input text.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Groq.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> CreateSpeechAsync(

            global::Groq.CreateSpeechRequest request,
            global::Groq.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generates audio from the input text.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Groq.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> CreateSpeechAsStreamAsync(

            global::Groq.CreateSpeechRequest request,
            global::Groq.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generates audio from the input text.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Groq.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Groq.AutoSDKHttpResponse<global::System.IO.Stream>> CreateSpeechAsStreamAsResponseAsync(

            global::Groq.CreateSpeechRequest request,
            global::Groq.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generates audio from the input text.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::Groq.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> CreateSpeechWriteToAsync(

            global::Groq.CreateSpeechRequest request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::Groq.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generates audio from the input text.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Groq.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Groq.AutoSDKHttpResponse<byte[]>> CreateSpeechAsResponseAsync(

            global::Groq.CreateSpeechRequest request,
            global::Groq.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generates audio from the input text.
        /// </summary>
        /// <param name="input">
        /// The text to generate audio for.<br/>
        /// Example: The quick brown fox jumped over the lazy dog
        /// </param>
        /// <param name="model">
        /// One of the [available TTS models](/docs/text-to-speech).<br/>
        /// Example: playai-tts
        /// </param>
        /// <param name="responseFormat">
        /// The format of the generated audio. Supported formats are `flac, mp3, mulaw, ogg, wav`.<br/>
        /// Default Value: mp3
        /// </param>
        /// <param name="sampleRate">
        /// The sample rate for generated audio<br/>
        /// Default Value: 48000<br/>
        /// Example: 48000
        /// </param>
        /// <param name="speed">
        /// The speed of the generated audio.<br/>
        /// Default Value: 1<br/>
        /// Example: 1
        /// </param>
        /// <param name="voice">
        /// The voice to use when generating the audio. List of voices can be found [here](/docs/text-to-speech).<br/>
        /// Example: Fritz-PlayAI
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> CreateSpeechAsync(
            string input,
            global::Groq.AnyOf<string, global::Groq.CreateSpeechRequestModel?> model,
            string voice,
            global::Groq.CreateSpeechRequestResponseFormat? responseFormat = default,
            int? sampleRate = default,
            double? speed = default,
            global::Groq.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}