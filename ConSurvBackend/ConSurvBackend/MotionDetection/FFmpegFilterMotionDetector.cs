using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;

namespace ConSurvBackend.Core.MotionDetection
{
    /// <summary>
    /// Concept 4: Lets FFmpeg measure the change of the images with its <c>scene</c>-score (filters <c>select</c> and <c>metadata</c>).
    /// The score is a measure for the whole image, so there is no position of the motion.
    /// </summary>
    public class FFmpegFilterMotionDetector : FFmpegProcessMotionDetectorBase
    {
        private static readonly Regex _SceneScoreLine = new Regex(@"^lavfi\.scene_score=(?<score>[0-9eE+\-.]+)\s*$", RegexOptions.Compiled);

        /// <summary>Width of the analyzed images in pixels. The height is chosen to keep the aspect-ratio.</summary>
        public int FrameWidth { get; set; } = 320;

        /// <summary>Amount of analyzed images per second.</summary>
        public int FramesPerSecond { get; set; } = 5;

        /// <summary>Motion is present if the scene-score (0-1) of an image is at least this value. Lower values are more sensitive.</summary>
        public double SceneScoreThreshold { get; set; } = 0.01;

        /// <inheritdoc />
        protected override void Analyze(string streamUrl, Action<bool> reportObservation, CancellationToken cancellationToken)
        {
            string[] arguments = new string[]
            {
                "-hide_banner", "-loglevel", "error",
                "-rtsp_transport", "tcp",
                "-i", streamUrl,
                "-an",
                "-vf", $"fps={this.FramesPerSecond},scale={this.FrameWidth}:-2,select=gte(scene\\,0),metadata=print:key=lavfi.scene_score:file=-",
                "-f", "null",
                "-",
            };
            using FFmpegProcess process = new FFmpegProcess(this.FFmpegExecutable, arguments, cancellationToken);
            StreamReader reader = process.StandardOutputReader;
            bool isFirstScore = true;
            string? line;
            while ((line = reader.ReadLine()) is not null)
            {
                if (!TryParseSceneScore(line, out double score))
                {
                    continue;
                }
                if (isFirstScore)
                {
                    // there is no previous image to compare with
                    isFirstScore = false;
                    continue;
                }
                reportObservation(score >= this.SceneScoreThreshold);
            }
            cancellationToken.ThrowIfCancellationRequested();
            throw new InvalidOperationException($"FFmpeg stopped delivering scores. {process.GetErrorOutput()}".Trim());
        }

        /// <summary>
        /// Reads the scene-score from a line which the <c>metadata</c>-filter of FFmpeg printed.
        /// </summary>
        /// <param name="line">A line of the output, for example <c>lavfi.scene_score=0.012345</c>.</param>
        /// <param name="score">The score if the line contains one.</param>
        /// <returns><see langword="true"/> if the line contains a scene-score.</returns>
        public static bool TryParseSceneScore(string line, out double score)
        {
            score = 0;
            Match match = _SceneScoreLine.Match(line);
            return match.Success && double.TryParse(match.Groups["score"].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out score);
        }
    }
}
