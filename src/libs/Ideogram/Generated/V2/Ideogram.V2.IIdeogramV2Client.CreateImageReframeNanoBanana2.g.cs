#nullable enable

namespace Ideogram.V2
{
    public partial interface IIdeogramV2Client
    {
        /// <summary>
        /// Reframe with Nano Banana 2<br/>
        /// Expand an image to a new aspect ratio with Nano Banana 2. Upload the<br/>
        /// source `image` using `multipart/form-data`. Always asynchronous:<br/>
        /// returns a `generation_id`; poll `GET /v2/generations/{generation_id}`<br/>
        /// for results.
        /// </summary>
        /// <param name="dryRun">
        /// Default Value: false
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.V2.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.V2.ReframeImageNanoBanana2Response> CreateImageReframeNanoBanana2Async(

            global::Ideogram.V2.ReframeNanoBanana2Request request,
            bool? dryRun = default,
            global::Ideogram.V2.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Reframe with Nano Banana 2<br/>
        /// Expand an image to a new aspect ratio with Nano Banana 2. Upload the<br/>
        /// source `image` using `multipart/form-data`. Always asynchronous:<br/>
        /// returns a `generation_id`; poll `GET /v2/generations/{generation_id}`<br/>
        /// for results.
        /// </summary>
        /// <param name="dryRun">
        /// Default Value: false
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.V2.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.V2.AutoSDKHttpResponse<global::Ideogram.V2.ReframeImageNanoBanana2Response>> CreateImageReframeNanoBanana2AsResponseAsync(

            global::Ideogram.V2.ReframeNanoBanana2Request request,
            bool? dryRun = default,
            global::Ideogram.V2.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Reframe with Nano Banana 2<br/>
        /// Expand an image to a new aspect ratio with Nano Banana 2. Upload the<br/>
        /// source `image` using `multipart/form-data`. Always asynchronous:<br/>
        /// returns a `generation_id`; poll `GET /v2/generations/{generation_id}`<br/>
        /// for results.
        /// </summary>
        /// <param name="dryRun">
        /// Default Value: false
        /// </param>
        /// <param name="image">
        /// The JPEG, PNG, or WEBP image to reframe (max 50MB).
        /// </param>
        /// <param name="imagename">
        /// The JPEG, PNG, or WEBP image to reframe (max 50MB).
        /// </param>
        /// <param name="aspectRatio">
        /// Aspect ratios Nano Banana 2 can reframe an image to.
        /// </param>
        /// <param name="numImages">
        /// The number of output images to generate.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.V2.ReframeImageNanoBanana2Response> CreateImageReframeNanoBanana2Async(
            byte[] image,
            string imagename,
            global::Ideogram.V2.NanoBanana2ReframeAspectRatio aspectRatio,
            bool? dryRun = default,
            int? numImages = default,
            global::Ideogram.V2.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Reframe with Nano Banana 2<br/>
        /// Expand an image to a new aspect ratio with Nano Banana 2. Upload the<br/>
        /// source `image` using `multipart/form-data`. Always asynchronous:<br/>
        /// returns a `generation_id`; poll `GET /v2/generations/{generation_id}`<br/>
        /// for results.
        /// </summary>
        /// <param name="dryRun">
        /// Default Value: false
        /// </param>
        /// <param name="image">
        /// The JPEG, PNG, or WEBP image to reframe (max 50MB).
        /// </param>
        /// <param name="imagename">
        /// The JPEG, PNG, or WEBP image to reframe (max 50MB).
        /// </param>
        /// <param name="aspectRatio">
        /// Aspect ratios Nano Banana 2 can reframe an image to.
        /// </param>
        /// <param name="numImages">
        /// The number of output images to generate.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.V2.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.V2.ReframeImageNanoBanana2Response> CreateImageReframeNanoBanana2Async(
            global::System.IO.Stream image,
            string imagename,
            global::Ideogram.V2.NanoBanana2ReframeAspectRatio aspectRatio,
            bool? dryRun = default,
            int? numImages = default,
            global::Ideogram.V2.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Reframe with Nano Banana 2<br/>
        /// Expand an image to a new aspect ratio with Nano Banana 2. Upload the<br/>
        /// source `image` using `multipart/form-data`. Always asynchronous:<br/>
        /// returns a `generation_id`; poll `GET /v2/generations/{generation_id}`<br/>
        /// for results.
        /// </summary>
        /// <param name="dryRun">
        /// Default Value: false
        /// </param>
        /// <param name="image">
        /// The JPEG, PNG, or WEBP image to reframe (max 50MB).
        /// </param>
        /// <param name="imagename">
        /// The JPEG, PNG, or WEBP image to reframe (max 50MB).
        /// </param>
        /// <param name="aspectRatio">
        /// Aspect ratios Nano Banana 2 can reframe an image to.
        /// </param>
        /// <param name="numImages">
        /// The number of output images to generate.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.V2.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.V2.AutoSDKHttpResponse<global::Ideogram.V2.ReframeImageNanoBanana2Response>> CreateImageReframeNanoBanana2AsResponseAsync(
            global::System.IO.Stream image,
            string imagename,
            global::Ideogram.V2.NanoBanana2ReframeAspectRatio aspectRatio,
            bool? dryRun = default,
            int? numImages = default,
            global::Ideogram.V2.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Reframe with Nano Banana 2<br/>
        /// Expand an image to a new aspect ratio with Nano Banana 2. Upload the<br/>
        /// source `image` using `multipart/form-data`. Always asynchronous:<br/>
        /// returns a `generation_id`; poll `GET /v2/generations/{generation_id}`<br/>
        /// for results.
        /// </summary>
        /// <param name="dryRun">
        /// Default Value: false
        /// </param>
        /// <param name="image">
        /// The memory to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename">
        /// The JPEG, PNG, or WEBP image to reframe (max 50MB).
        /// </param>
        /// <param name="aspectRatio">
        /// Aspect ratios Nano Banana 2 can reframe an image to.
        /// </param>
        /// <param name="numImages">
        /// The number of output images to generate.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.V2.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.V2.ReframeImageNanoBanana2Response> CreateImageReframeNanoBanana2Async(
            global::System.ReadOnlyMemory<byte> image,
            string imagename,
            global::Ideogram.V2.NanoBanana2ReframeAspectRatio aspectRatio,
            bool? dryRun = default,
            int? numImages = default,
            global::Ideogram.V2.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Reframe with Nano Banana 2<br/>
        /// Expand an image to a new aspect ratio with Nano Banana 2. Upload the<br/>
        /// source `image` using `multipart/form-data`. Always asynchronous:<br/>
        /// returns a `generation_id`; poll `GET /v2/generations/{generation_id}`<br/>
        /// for results.
        /// </summary>
        /// <param name="dryRun">
        /// Default Value: false
        /// </param>
        /// <param name="image">
        /// The sequence to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename">
        /// The JPEG, PNG, or WEBP image to reframe (max 50MB).
        /// </param>
        /// <param name="aspectRatio">
        /// Aspect ratios Nano Banana 2 can reframe an image to.
        /// </param>
        /// <param name="numImages">
        /// The number of output images to generate.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.V2.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.V2.ReframeImageNanoBanana2Response> CreateImageReframeNanoBanana2Async(
            global::System.Buffers.ReadOnlySequence<byte> image,
            string imagename,
            global::Ideogram.V2.NanoBanana2ReframeAspectRatio aspectRatio,
            bool? dryRun = default,
            int? numImages = default,
            global::Ideogram.V2.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}