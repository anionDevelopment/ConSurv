using FFmpeg.AutoGen;
using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace ConSurvBackend.Core.MotionDetection
{
    /// <summary>
    /// Concept 3: Reads the motion-vectors which the encoder of the camera already computed (H.264/H.265).
    /// Motion is present if enough blocks have a vector which is long enough. Keyframes contain no vectors and are ignored.
    /// </summary>
    /// <remarks>
    /// In contrast to the other detectors this one decodes the stream inside of the backend-process
    /// with the native FFmpeg-libraries (libavformat, libavcodec, ...), which have to be installed on the host/in the container.
    /// </remarks>
    public unsafe class MotionVectorMotionDetector : MotionDetectorBase
    {
        private static readonly object _InitializationLock = new object();
        private static bool _LibrariesAreInitialized;

        /// <summary>A vector counts as movement if its length in pixels is at least this value. Lower values are more sensitive.</summary>
        public double MinimalVectorLength { get; set; } = 2;

        /// <summary>Motion is present if at least this amount of blocks have a vector which counts as movement. Lower values are more sensitive.</summary>
        public int MinimalMovingBlocks { get; set; } = 8;

        /// <summary>The folder which contains the native FFmpeg-libraries. Empty to use the default-locations of the system.</summary>
        public string FFmpegLibraryFolder { get; set; } = string.Empty;

        /// <summary>The timeout of network-operations. Also determines how long it takes at most until a stop of the detection takes effect.</summary>
        public TimeSpan NetworkTimeout { get; set; } = TimeSpan.FromSeconds(10);

        /// <inheritdoc />
        protected override void Analyze(string streamUrl, Action<bool> reportObservation, CancellationToken cancellationToken)
        {
            this.InitializeLibraries();
            AVFormatContext* formatContext = null;
            AVCodecContext* codecContext = null;
            AVPacket* packet = null;
            AVFrame* frame = null;
            try
            {
                AVDictionary* formatOptions = null;
                ffmpeg.av_dict_set(&formatOptions, "rtsp_transport", "tcp", 0);
                ffmpeg.av_dict_set(&formatOptions, "timeout", ((long)this.NetworkTimeout.TotalMicroseconds).ToString(), 0);
                AVFormatContext* openedContext = null;
                int result = ffmpeg.avformat_open_input(&openedContext, streamUrl, null, &formatOptions);
                ffmpeg.av_dict_free(&formatOptions);
                ThrowIfError(result, "open the stream");
                formatContext = openedContext;
                ThrowIfError(ffmpeg.avformat_find_stream_info(formatContext, null), "read the stream-information");

                AVCodec* codec = null;
                int streamIndex = ffmpeg.av_find_best_stream(formatContext, AVMediaType.AVMEDIA_TYPE_VIDEO, -1, -1, &codec, 0);
                ThrowIfError(streamIndex, "find the video-stream");
                codecContext = ffmpeg.avcodec_alloc_context3(codec);
                ThrowIfError(ffmpeg.avcodec_parameters_to_context(codecContext, formatContext->streams[streamIndex]->codecpar), "configure the decoder");
                AVDictionary* codecOptions = null;
                ffmpeg.av_dict_set(&codecOptions, "flags2", "+export_mvs", 0);
                result = ffmpeg.avcodec_open2(codecContext, codec, &codecOptions);
                ffmpeg.av_dict_free(&codecOptions);
                ThrowIfError(result, "open the decoder");

                packet = ffmpeg.av_packet_alloc();
                frame = ffmpeg.av_frame_alloc();
                while (!cancellationToken.IsCancellationRequested)
                {
                    result = ffmpeg.av_read_frame(formatContext, packet);
                    if (result < 0)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        ThrowIfError(result, "read from the stream");
                    }
                    try
                    {
                        if (packet->stream_index != streamIndex)
                        {
                            continue;
                        }
                        ThrowIfError(ffmpeg.avcodec_send_packet(codecContext, packet), "decode a packet");
                        while (ffmpeg.avcodec_receive_frame(codecContext, frame) == 0)
                        {
                            AVFrameSideData* sideData = ffmpeg.av_frame_get_side_data(frame, AVFrameSideDataType.AV_FRAME_DATA_MOTION_VECTORS);
                            if (sideData != null)
                            {
                                ReadOnlySpan<AVMotionVector> vectors = new ReadOnlySpan<AVMotionVector>(sideData->data, (int)(sideData->size / (ulong)sizeof(AVMotionVector)));
                                reportObservation(CountMovingBlocks(vectors, this.MinimalVectorLength) >= this.MinimalMovingBlocks);
                            }
                            ffmpeg.av_frame_unref(frame);
                        }
                    }
                    finally
                    {
                        ffmpeg.av_packet_unref(packet);
                    }
                }
            }
            finally
            {
                if (frame != null)
                {
                    AVFrame* frameToFree = frame;
                    ffmpeg.av_frame_free(&frameToFree);
                }
                if (packet != null)
                {
                    AVPacket* packetToFree = packet;
                    ffmpeg.av_packet_free(&packetToFree);
                }
                if (codecContext != null)
                {
                    AVCodecContext* codecContextToFree = codecContext;
                    ffmpeg.avcodec_free_context(&codecContextToFree);
                }
                if (formatContext != null)
                {
                    AVFormatContext* formatContextToClose = formatContext;
                    ffmpeg.avformat_close_input(&formatContextToClose);
                }
            }
        }

        /// <summary>
        /// Counts the vectors which are long enough to count as movement.
        /// </summary>
        /// <param name="vectors">The motion-vectors of one frame.</param>
        /// <param name="minimalLength">The minimal length of a vector in pixels.</param>
        public static int CountMovingBlocks(ReadOnlySpan<AVMotionVector> vectors, double minimalLength)
        {
            int count = 0;
            foreach (AVMotionVector vector in vectors)
            {
                double scale = vector.motion_scale == 0 ? 1 : vector.motion_scale;
                double length = Math.Sqrt((double)vector.motion_x * vector.motion_x + (double)vector.motion_y * vector.motion_y) / scale;
                if (length >= minimalLength)
                {
                    count++;
                }
            }
            return count;
        }

        private void InitializeLibraries()
        {
            lock (_InitializationLock)
            {
                if (_LibrariesAreInitialized)
                {
                    return;
                }
                if (!string.IsNullOrWhiteSpace(this.FFmpegLibraryFolder))
                {
                    ffmpeg.RootPath = this.FFmpegLibraryFolder;
                }
                DynamicallyLoadedBindings.Initialize();
                _LibrariesAreInitialized = true;
            }
        }

        private static void ThrowIfError(int result, string action)
        {
            if (result < 0)
            {
                throw new InvalidOperationException($"Could not {action}: FFmpeg-error {result}.");
            }
        }
    }

    /// <summary>
    /// Mirrors the native FFmpeg struct AVMotionVector (libavutil/motion_vector.h), which is not part of FFmpeg.AutoGen.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct AVMotionVector
    {
        public int source;
        public byte w;
        public byte h;
        public short src_x;
        public short src_y;
        public short dst_x;
        public short dst_y;
        public ulong flags;
        public int motion_x;
        public int motion_y;
        public ushort motion_scale;
    }
}
