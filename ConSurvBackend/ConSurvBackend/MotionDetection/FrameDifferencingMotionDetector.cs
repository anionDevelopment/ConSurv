using System;
using System.IO;
using System.Threading;

namespace ConSurvBackend.Core.MotionDetection
{
    /// <summary>
    /// Concept 1: Compares every image of the stream with the previous one. FFmpeg delivers small grayscale-images,
    /// the images are compared block-wise, and motion is reported if enough blocks changed.
    /// </summary>
    public class FrameDifferencingMotionDetector : FFmpegProcessMotionDetectorBase
    {
        /// <summary>Width of the analyzed images in pixels.</summary>
        public int FrameWidth { get; set; } = 320;

        /// <summary>Height of the analyzed images in pixels.</summary>
        public int FrameHeight { get; set; } = 180;

        /// <summary>Amount of analyzed images per second.</summary>
        public int FramesPerSecond { get; set; } = 5;

        /// <summary>Edge-length of the blocks in pixels. Blocks (and not pixels) are compared to be robust against noise.</summary>
        public int BlockSize { get; set; } = 16;

        /// <summary>A block counts as changed if the mean absolute difference of its pixels (0-255) is above this value. Lower values are more sensitive.</summary>
        public int BlockDifferenceThreshold { get; set; } = 12;

        /// <summary>Motion is present if at least this share (0-1) of the blocks changed. Lower values are more sensitive.</summary>
        public double ChangedBlockRatioThreshold { get; set; } = 0.01;

        /// <inheritdoc />
        protected override void Analyze(string streamUrl, Action<bool> reportObservation, CancellationToken cancellationToken)
        {
            string[] arguments = new string[]
            {
                "-hide_banner", "-loglevel", "error",
                "-rtsp_transport", "tcp",
                "-i", streamUrl,
                "-an",
                "-vf", $"fps={this.FramesPerSecond},scale={this.FrameWidth}:{this.FrameHeight}",
                "-pix_fmt", "gray",
                "-f", "rawvideo",
                "pipe:1",
            };
            using FFmpegProcess process = new FFmpegProcess(this.FFmpegExecutable, arguments, cancellationToken);
            int frameSize = this.FrameWidth * this.FrameHeight;
            byte[] previous = new byte[frameSize];
            byte[] current = new byte[frameSize];
            bool hasPrevious = false;
            Stream output = process.StandardOutput;
            while (!cancellationToken.IsCancellationRequested)
            {
                if (!ReadFully(output, current))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    throw new InvalidOperationException($"FFmpeg stopped delivering images. {process.GetErrorOutput()}".Trim());
                }
                if (hasPrevious)
                {
                    double ratio = CalculateChangedBlockRatio(previous, current, this.FrameWidth, this.FrameHeight, this.BlockSize, this.BlockDifferenceThreshold);
                    reportObservation(ratio >= this.ChangedBlockRatioThreshold);
                }
                (previous, current) = (current, previous);
                hasPrevious = true;
            }
        }

        private static bool ReadFully(Stream stream, byte[] buffer)
        {
            int read = 0;
            while (read < buffer.Length)
            {
                int amount = stream.Read(buffer, read, buffer.Length - read);
                if (amount <= 0)
                {
                    return false;
                }
                read += amount;
            }
            return true;
        }

        /// <summary>
        /// Calculates the share of blocks which differ between two grayscale-images.
        /// </summary>
        /// <param name="previous">The previous image (one byte per pixel, row after row).</param>
        /// <param name="current">The current image in the same format.</param>
        /// <param name="width">The width of the images.</param>
        /// <param name="height">The height of the images.</param>
        /// <param name="blockSize">The edge-length of a block. Blocks at the border may be smaller.</param>
        /// <param name="blockDifferenceThreshold">A block changed if the mean absolute difference of its pixels is greater than this value.</param>
        /// <returns>The share of changed blocks, between 0 and 1.</returns>
        public static double CalculateChangedBlockRatio(ReadOnlySpan<byte> previous, ReadOnlySpan<byte> current, int width, int height, int blockSize, int blockDifferenceThreshold)
        {
            if (width <= 0 || height <= 0 || blockSize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(width), "The dimensions and the block-size must be positive.");
            }
            if (previous.Length != width * height || current.Length != width * height)
            {
                throw new ArgumentException("The images do not have the size width*height.");
            }
            int changedBlocks = 0;
            int totalBlocks = 0;
            for (int blockY = 0; blockY < height; blockY += blockSize)
            {
                int endY = Math.Min(blockY + blockSize, height);
                for (int blockX = 0; blockX < width; blockX += blockSize)
                {
                    int endX = Math.Min(blockX + blockSize, width);
                    long sum = 0;
                    for (int y = blockY; y < endY; y++)
                    {
                        int rowOffset = y * width;
                        for (int x = blockX; x < endX; x++)
                        {
                            sum += Math.Abs(previous[rowOffset + x] - current[rowOffset + x]);
                        }
                    }
                    int pixels = (endY - blockY) * (endX - blockX);
                    totalBlocks++;
                    if ((double)sum / pixels > blockDifferenceThreshold)
                    {
                        changedBlocks++;
                    }
                }
            }
            return (double)changedBlocks / totalBlocks;
        }
    }
}
