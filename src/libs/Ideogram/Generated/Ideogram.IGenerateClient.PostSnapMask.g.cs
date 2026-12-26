#nullable enable

namespace Ideogram
{
    public partial interface IGenerateClient
    {
        /// <summary>
        /// Snap a hand-drawn mask to the selected object<br/>
        /// Refine a hand-drawn binary mask to the object it marks. Supply the source image and a mask with the same dimensions; white (&gt;= 128) marks the object. The response is a binary PNG mask with white pixels marking the snapped object.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> PostSnapMaskAsync(

            global::Ideogram.SnapMaskRequest request,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Snap a hand-drawn mask to the selected object<br/>
        /// Refine a hand-drawn binary mask to the object it marks. Supply the source image and a mask with the same dimensions; white (&gt;= 128) marks the object. The response is a binary PNG mask with white pixels marking the snapped object.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> PostSnapMaskAsStreamAsync(

            global::Ideogram.SnapMaskRequest request,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Snap a hand-drawn mask to the selected object<br/>
        /// Refine a hand-drawn binary mask to the object it marks. Supply the source image and a mask with the same dimensions; white (&gt;= 128) marks the object. The response is a binary PNG mask with white pixels marking the snapped object.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.AutoSDKHttpResponse<global::System.IO.Stream>> PostSnapMaskAsStreamAsResponseAsync(

            global::Ideogram.SnapMaskRequest request,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Snap a hand-drawn mask to the selected object<br/>
        /// Refine a hand-drawn binary mask to the object it marks. Supply the source image and a mask with the same dimensions; white (&gt;= 128) marks the object. The response is a binary PNG mask with white pixels marking the snapped object.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> PostSnapMaskWriteToAsync(

            global::Ideogram.SnapMaskRequest request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Snap a hand-drawn mask to the selected object<br/>
        /// Refine a hand-drawn binary mask to the object it marks. Supply the source image and a mask with the same dimensions; white (&gt;= 128) marks the object. The response is a binary PNG mask with white pixels marking the snapped object.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.AutoSDKHttpResponse<byte[]>> PostSnapMaskAsResponseAsync(

            global::Ideogram.SnapMaskRequest request,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Snap a hand-drawn mask to the selected object<br/>
        /// Refine a hand-drawn binary mask to the object it marks. Supply the source image and a mask with the same dimensions; white (&gt;= 128) marks the object. The response is a binary PNG mask with white pixels marking the snapped object.
        /// </summary>
        /// <param name="image">
        /// The source image containing the object (max size 25MB); only JPEG, WebP and PNG formats are supported at this time.
        /// </param>
        /// <param name="imagename">
        /// The source image containing the object (max size 25MB); only JPEG, WebP and PNG formats are supported at this time.
        /// </param>
        /// <param name="mask">
        /// A hand-drawn binary mask the same size as the image; white (&gt;= 128) marks the object to snap. Only JPEG, WebP and PNG formats are supported.
        /// </param>
        /// <param name="maskname">
        /// A hand-drawn binary mask the same size as the image; white (&gt;= 128) marks the object to snap. Only JPEG, WebP and PNG formats are supported.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> PostSnapMaskAsync(
            byte[] image,
            string imagename,
            byte[] mask,
            string maskname,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Snap a hand-drawn mask to the selected object<br/>
        /// Refine a hand-drawn binary mask to the object it marks. Supply the source image and a mask with the same dimensions; white (&gt;= 128) marks the object. The response is a binary PNG mask with white pixels marking the snapped object.
        /// </summary>
        /// <param name="image">
        /// The source image containing the object (max size 25MB); only JPEG, WebP and PNG formats are supported at this time.
        /// </param>
        /// <param name="imagename">
        /// The source image containing the object (max size 25MB); only JPEG, WebP and PNG formats are supported at this time.
        /// </param>
        /// <param name="mask">
        /// A hand-drawn binary mask the same size as the image; white (&gt;= 128) marks the object to snap. Only JPEG, WebP and PNG formats are supported.
        /// </param>
        /// <param name="maskname">
        /// A hand-drawn binary mask the same size as the image; white (&gt;= 128) marks the object to snap. Only JPEG, WebP and PNG formats are supported.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> PostSnapMaskAsync(
            global::System.IO.Stream image,
            string imagename,
            global::System.IO.Stream mask,
            string maskname,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Snap a hand-drawn mask to the selected object<br/>
        /// Refine a hand-drawn binary mask to the object it marks. Supply the source image and a mask with the same dimensions; white (&gt;= 128) marks the object. The response is a binary PNG mask with white pixels marking the snapped object.
        /// </summary>
        /// <param name="image">
        /// The source image containing the object (max size 25MB); only JPEG, WebP and PNG formats are supported at this time.
        /// </param>
        /// <param name="imagename">
        /// The source image containing the object (max size 25MB); only JPEG, WebP and PNG formats are supported at this time.
        /// </param>
        /// <param name="mask">
        /// A hand-drawn binary mask the same size as the image; white (&gt;= 128) marks the object to snap. Only JPEG, WebP and PNG formats are supported.
        /// </param>
        /// <param name="maskname">
        /// A hand-drawn binary mask the same size as the image; white (&gt;= 128) marks the object to snap. Only JPEG, WebP and PNG formats are supported.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> PostSnapMaskAsStreamAsync(
            global::System.IO.Stream image,
            string imagename,
            global::System.IO.Stream mask,
            string maskname,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Snap a hand-drawn mask to the selected object<br/>
        /// Refine a hand-drawn binary mask to the object it marks. Supply the source image and a mask with the same dimensions; white (&gt;= 128) marks the object. The response is a binary PNG mask with white pixels marking the snapped object.
        /// </summary>
        /// <param name="image">
        /// The source image containing the object (max size 25MB); only JPEG, WebP and PNG formats are supported at this time.
        /// </param>
        /// <param name="imagename">
        /// The source image containing the object (max size 25MB); only JPEG, WebP and PNG formats are supported at this time.
        /// </param>
        /// <param name="mask">
        /// A hand-drawn binary mask the same size as the image; white (&gt;= 128) marks the object to snap. Only JPEG, WebP and PNG formats are supported.
        /// </param>
        /// <param name="maskname">
        /// A hand-drawn binary mask the same size as the image; white (&gt;= 128) marks the object to snap. Only JPEG, WebP and PNG formats are supported.
        /// </param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.AutoSDKHttpResponse<global::System.IO.Stream>> PostSnapMaskAsStreamAsResponseAsync(
            global::System.IO.Stream image,
            string imagename,
            global::System.IO.Stream mask,
            string maskname,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Snap a hand-drawn mask to the selected object<br/>
        /// Refine a hand-drawn binary mask to the object it marks. Supply the source image and a mask with the same dimensions; white (&gt;= 128) marks the object. The response is a binary PNG mask with white pixels marking the snapped object.
        /// </summary>
        /// <param name="image">
        /// The source image containing the object (max size 25MB); only JPEG, WebP and PNG formats are supported at this time.
        /// </param>
        /// <param name="imagename">
        /// The source image containing the object (max size 25MB); only JPEG, WebP and PNG formats are supported at this time.
        /// </param>
        /// <param name="mask">
        /// A hand-drawn binary mask the same size as the image; white (&gt;= 128) marks the object to snap. Only JPEG, WebP and PNG formats are supported.
        /// </param>
        /// <param name="maskname">
        /// A hand-drawn binary mask the same size as the image; white (&gt;= 128) marks the object to snap. Only JPEG, WebP and PNG formats are supported.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Ideogram.AutoSDKHttpResponse<byte[]>> PostSnapMaskAsResponseAsync(
            global::System.IO.Stream image,
            string imagename,
            global::System.IO.Stream mask,
            string maskname,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Snap a hand-drawn mask to the selected object<br/>
        /// Refine a hand-drawn binary mask to the object it marks. Supply the source image and a mask with the same dimensions; white (&gt;= 128) marks the object. The response is a binary PNG mask with white pixels marking the snapped object.
        /// </summary>
        /// <param name="image">
        /// The memory to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename">
        /// The source image containing the object (max size 25MB); only JPEG, WebP and PNG formats are supported at this time.
        /// </param>
        /// <param name="mask">
        /// The memory to send as the multipart 'mask' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="maskname">
        /// A hand-drawn binary mask the same size as the image; white (&gt;= 128) marks the object to snap. Only JPEG, WebP and PNG formats are supported.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> PostSnapMaskAsync(
            global::System.ReadOnlyMemory<byte> image,
            string imagename,
            global::System.ReadOnlyMemory<byte> mask,
            string maskname,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Snap a hand-drawn mask to the selected object<br/>
        /// Refine a hand-drawn binary mask to the object it marks. Supply the source image and a mask with the same dimensions; white (&gt;= 128) marks the object. The response is a binary PNG mask with white pixels marking the snapped object.
        /// </summary>
        /// <param name="image">
        /// The memory to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename">
        /// The source image containing the object (max size 25MB); only JPEG, WebP and PNG formats are supported at this time.
        /// </param>
        /// <param name="mask">
        /// The memory to send as the multipart 'mask' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="maskname">
        /// A hand-drawn binary mask the same size as the image; white (&gt;= 128) marks the object to snap. Only JPEG, WebP and PNG formats are supported.
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to chunk by chunk, without materializing a byte array. If the call fails after some body bytes were read, the destination may already contain a partial body.</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> PostSnapMaskWriteToAsync(
            global::System.ReadOnlyMemory<byte> image,
            string imagename,
            global::System.ReadOnlyMemory<byte> mask,
            string maskname,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Snap a hand-drawn mask to the selected object<br/>
        /// Refine a hand-drawn binary mask to the object it marks. Supply the source image and a mask with the same dimensions; white (&gt;= 128) marks the object. The response is a binary PNG mask with white pixels marking the snapped object.
        /// </summary>
        /// <param name="image">
        /// The sequence to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename">
        /// The source image containing the object (max size 25MB); only JPEG, WebP and PNG formats are supported at this time.
        /// </param>
        /// <param name="mask">
        /// The sequence to send as the multipart 'mask' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="maskname">
        /// A hand-drawn binary mask the same size as the image; white (&gt;= 128) marks the object to snap. Only JPEG, WebP and PNG formats are supported.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> PostSnapMaskAsync(
            global::System.Buffers.ReadOnlySequence<byte> image,
            string imagename,
            global::System.Buffers.ReadOnlySequence<byte> mask,
            string maskname,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Snap a hand-drawn mask to the selected object<br/>
        /// Refine a hand-drawn binary mask to the object it marks. Supply the source image and a mask with the same dimensions; white (&gt;= 128) marks the object. The response is a binary PNG mask with white pixels marking the snapped object.
        /// </summary>
        /// <param name="image">
        /// The sequence to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename">
        /// The source image containing the object (max size 25MB); only JPEG, WebP and PNG formats are supported at this time.
        /// </param>
        /// <param name="mask">
        /// The sequence to send as the multipart 'mask' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="maskname">
        /// A hand-drawn binary mask the same size as the image; white (&gt;= 128) marks the object to snap. Only JPEG, WebP and PNG formats are supported.
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to chunk by chunk, without materializing a byte array. If the call fails after some body bytes were read, the destination may already contain a partial body.</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ideogram.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> PostSnapMaskWriteToAsync(
            global::System.Buffers.ReadOnlySequence<byte> image,
            string imagename,
            global::System.Buffers.ReadOnlySequence<byte> mask,
            string maskname,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::Ideogram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}