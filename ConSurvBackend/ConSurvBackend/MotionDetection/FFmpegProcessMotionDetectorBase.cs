using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

namespace ConSurvBackend.Core.MotionDetection
{
    /// <summary>
    /// Base of the motion-detectors which let an own FFmpeg-process analyze the stream. The stream is decoded
    /// outside of the backend-process.
    /// </summary>
    public abstract class FFmpegProcessMotionDetectorBase : MotionDetectorBase
    {
        /// <summary>
        /// A started FFmpeg-process which is killed when it is disposed.
        /// </summary>
        protected sealed class FFmpegProcess : IDisposable
        {
            private const int MaximalAmountOfKeptErrorLines = 20;
            private readonly Process _Process;
            private readonly Queue<string> _ErrorLines = new Queue<string>();
            private readonly CancellationTokenRegistration _Registration;

            public FFmpegProcess(string executable, IEnumerable<string> arguments, CancellationToken cancellationToken)
            {
                ProcessStartInfo startInfo = new ProcessStartInfo(executable)
                {
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    RedirectStandardInput = false,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                };
                foreach (string argument in arguments)
                {
                    startInfo.ArgumentList.Add(argument);
                }
                this._Process = new Process() { StartInfo = startInfo };
                this._Process.ErrorDataReceived += (sender, e) =>
                {
                    if (e.Data is not null)
                    {
                        lock (this._ErrorLines)
                        {
                            this._ErrorLines.Enqueue(e.Data);
                            while (this._ErrorLines.Count > MaximalAmountOfKeptErrorLines)
                            {
                                this._ErrorLines.Dequeue();
                            }
                        }
                    }
                };
                this._Process.Start();
                this._Process.BeginErrorReadLine();
                this._Registration = cancellationToken.Register(this.Kill);
            }

            public Stream StandardOutput => this._Process.StandardOutput.BaseStream;

            public StreamReader StandardOutputReader => this._Process.StandardOutput;

            public string GetErrorOutput()
            {
                lock (this._ErrorLines)
                {
                    StringBuilder result = new StringBuilder();
                    foreach (string line in this._ErrorLines)
                    {
                        result.AppendLine(line);
                    }
                    return result.ToString().Trim();
                }
            }

            private void Kill()
            {
                try
                {
                    if (!this._Process.HasExited)
                    {
                        this._Process.Kill(true);
                    }
                }
                catch (InvalidOperationException)
                {
                    // already exited
                }
            }

            public void Dispose()
            {
                this._Registration.Dispose();
                this.Kill();
                this._Process.Dispose();
            }
        }

        /// <summary>
        /// The FFmpeg-executable (name or path).
        /// </summary>
        public string FFmpegExecutable { get; set; } = "ffmpeg";
    }
}
