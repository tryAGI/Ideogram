#nullable enable

namespace Ideogram
{
    public partial interface IGenerateClient
    {
        /// <summary>
        /// Layerize Text<br/>
        /// Analyzes an image to detect text regions, then returns each detected text block with its position, content, font information, and styling.<br/>
        /// The response includes a text-erased base image (background with all text removed) and a flat list of detected text blocks.<br/>
        /// Supported image formats include JPEG, PNG, and WebP (max size 25MB).<br/>
        /// Image links are available for a limited period of time; if you would like to keep the image, you must download it.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.LayerizeTextResponse> PostLayerizeTextV3Async(

            global::Ideogram.LayerizeTextRequest request,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Layerize Text<br/>
        /// Analyzes an image to detect text regions, then returns each detected text block with its position, content, font information, and styling.<br/>
        /// The response includes a text-erased base image (background with all text removed) and a flat list of detected text blocks.<br/>
        /// Supported image formats include JPEG, PNG, and WebP (max size 25MB).<br/>
        /// Image links are available for a limited period of time; if you would like to keep the image, you must download it.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.AutoSDKHttpResponse<global::Ideogram.LayerizeTextResponse>> PostLayerizeTextV3AsResponseAsync(

            global::Ideogram.LayerizeTextRequest request,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Layerize Text<br/>
        /// Analyzes an image to detect text regions, then returns each detected text block with its position, content, font information, and styling.<br/>
        /// The response includes a text-erased base image (background with all text removed) and a flat list of detected text blocks.<br/>
        /// Supported image formats include JPEG, PNG, and WebP (max size 25MB).<br/>
        /// Image links are available for a limited period of time; if you would like to keep the image, you must download it.
        /// </summary>
        /// <param name="image">
        /// The image to analyze for text detection. The image should be in JPEG, PNG, or WebP format (max size 25MB).
        /// </param>
        /// <param name="imagename">
        /// The image to analyze for text detection. The image should be in JPEG, PNG, or WebP format (max size 25MB).
        /// </param>
        /// <param name="prompt">
        /// An optional text description of the image. If not provided, a description will be auto-generated from the image.
        /// </param>
        /// <param name="seed">
        /// Random seed. Set for reproducible generation.<br/>
        /// Example: 12345
        /// </param>
        /// <param name="fontCandidateFiles">
        /// Candidate font files to make available for text style matching. Supported formats .ttf, .otf, .woff, .woff2 (max 5MB each, maximum 5 files).
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.LayerizeTextResponse> PostLayerizeTextV3Async(
            byte[] image,
            string imagename,
            string? prompt = default,
            int? seed = default,
            global::System.Collections.Generic.IList<byte[]>? fontCandidateFiles = default,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Layerize Text<br/>
        /// Analyzes an image to detect text regions, then returns each detected text block with its position, content, font information, and styling.<br/>
        /// The response includes a text-erased base image (background with all text removed) and a flat list of detected text blocks.<br/>
        /// Supported image formats include JPEG, PNG, and WebP (max size 25MB).<br/>
        /// Image links are available for a limited period of time; if you would like to keep the image, you must download it.
        /// </summary>
        /// <param name="image">
        /// The image to analyze for text detection. The image should be in JPEG, PNG, or WebP format (max size 25MB).
        /// </param>
        /// <param name="imagename">
        /// The image to analyze for text detection. The image should be in JPEG, PNG, or WebP format (max size 25MB).
        /// </param>
        /// <param name="prompt">
        /// An optional text description of the image. If not provided, a description will be auto-generated from the image.
        /// </param>
        /// <param name="seed">
        /// Random seed. Set for reproducible generation.<br/>
        /// Example: 12345
        /// </param>
        /// <param name="fontCandidateFiles">
        /// Candidate font files to make available for text style matching. Supported formats .ttf, .otf, .woff, .woff2 (max 5MB each, maximum 5 files).
        /// </param>
        /// <param name="fontCandidateFilesFileNames">
        /// Optional file names to use for the multipart 'font_candidate_files' file parts.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.LayerizeTextResponse> PostLayerizeTextV3Async(
            global::System.IO.Stream image,
            string imagename,
            string? prompt = default,
            int? seed = default,
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream>? fontCandidateFiles = default,
            global::System.Collections.Generic.IReadOnlyList<string>? fontCandidateFilesFileNames = default,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Layerize Text<br/>
        /// Analyzes an image to detect text regions, then returns each detected text block with its position, content, font information, and styling.<br/>
        /// The response includes a text-erased base image (background with all text removed) and a flat list of detected text blocks.<br/>
        /// Supported image formats include JPEG, PNG, and WebP (max size 25MB).<br/>
        /// Image links are available for a limited period of time; if you would like to keep the image, you must download it.
        /// </summary>
        /// <param name="image">
        /// The image to analyze for text detection. The image should be in JPEG, PNG, or WebP format (max size 25MB).
        /// </param>
        /// <param name="imagename">
        /// The image to analyze for text detection. The image should be in JPEG, PNG, or WebP format (max size 25MB).
        /// </param>
        /// <param name="prompt">
        /// An optional text description of the image. If not provided, a description will be auto-generated from the image.
        /// </param>
        /// <param name="seed">
        /// Random seed. Set for reproducible generation.<br/>
        /// Example: 12345
        /// </param>
        /// <param name="fontCandidateFiles">
        /// Candidate font files to make available for text style matching. Supported formats .ttf, .otf, .woff, .woff2 (max 5MB each, maximum 5 files).
        /// </param>
        /// <param name="fontCandidateFilesFileNames">
        /// Optional file names to use for the multipart 'font_candidate_files' file parts.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.AutoSDKHttpResponse<global::Ideogram.LayerizeTextResponse>> PostLayerizeTextV3AsResponseAsync(
            global::System.IO.Stream image,
            string imagename,
            string? prompt = default,
            int? seed = default,
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream>? fontCandidateFiles = default,
            global::System.Collections.Generic.IReadOnlyList<string>? fontCandidateFilesFileNames = default,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Layerize Text<br/>
        /// Analyzes an image to detect text regions, then returns each detected text block with its position, content, font information, and styling.<br/>
        /// The response includes a text-erased base image (background with all text removed) and a flat list of detected text blocks.<br/>
        /// Supported image formats include JPEG, PNG, and WebP (max size 25MB).<br/>
        /// Image links are available for a limited period of time; if you would like to keep the image, you must download it.
        /// </summary>
        /// <param name="image">
        /// The memory to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename">
        /// The image to analyze for text detection. The image should be in JPEG, PNG, or WebP format (max size 25MB).
        /// </param>
        /// <param name="prompt">
        /// An optional text description of the image. If not provided, a description will be auto-generated from the image.
        /// </param>
        /// <param name="seed">
        /// Random seed. Set for reproducible generation.<br/>
        /// Example: 12345
        /// </param>
        /// <param name="fontCandidateFiles">
        /// The memory parts to send as multipart 'font_candidate_files' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="fontCandidateFilesFileNames">
        /// Optional file names to use for the multipart 'font_candidate_files' file parts.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.LayerizeTextResponse> PostLayerizeTextV3Async(
            global::System.ReadOnlyMemory<byte> image,
            string imagename,
            string? prompt = default,
            int? seed = default,
            global::System.Collections.Generic.IReadOnlyList<global::System.ReadOnlyMemory<byte>>? fontCandidateFiles = default,
            global::System.Collections.Generic.IReadOnlyList<string>? fontCandidateFilesFileNames = default,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Layerize Text<br/>
        /// Analyzes an image to detect text regions, then returns each detected text block with its position, content, font information, and styling.<br/>
        /// The response includes a text-erased base image (background with all text removed) and a flat list of detected text blocks.<br/>
        /// Supported image formats include JPEG, PNG, and WebP (max size 25MB).<br/>
        /// Image links are available for a limited period of time; if you would like to keep the image, you must download it.
        /// </summary>
        /// <param name="image">
        /// The sequence to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename">
        /// The image to analyze for text detection. The image should be in JPEG, PNG, or WebP format (max size 25MB).
        /// </param>
        /// <param name="prompt">
        /// An optional text description of the image. If not provided, a description will be auto-generated from the image.
        /// </param>
        /// <param name="seed">
        /// Random seed. Set for reproducible generation.<br/>
        /// Example: 12345
        /// </param>
        /// <param name="fontCandidateFiles">
        /// The sequence parts to send as multipart 'font_candidate_files' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="fontCandidateFilesFileNames">
        /// Optional file names to use for the multipart 'font_candidate_files' file parts.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.LayerizeTextResponse> PostLayerizeTextV3Async(
            global::System.Buffers.ReadOnlySequence<byte> image,
            string imagename,
            string? prompt = default,
            int? seed = default,
            global::System.Collections.Generic.IReadOnlyList<global::System.Buffers.ReadOnlySequence<byte>>? fontCandidateFiles = default,
            global::System.Collections.Generic.IReadOnlyList<string>? fontCandidateFilesFileNames = default,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}