using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ConSurvBackend.Core.MotionDetection
{
    /// <summary>
    /// Common part of the motion-detectors: administration of the analysis per camera (one task per camera, restart after a failure)
    /// and the conversion of observations into events. A concrete detector only implements the analysis of one stream.
    /// </summary>
    public abstract class MotionDetectorBase : IMotionDetector
    {
        private sealed class Session
        {
            public Session(string streamUrl, MotionStateMachine stateMachine)
            {
                this.StreamUrl = streamUrl;
                this.StateMachine = stateMachine;
            }

            public string StreamUrl { get; }
            public MotionStateMachine StateMachine { get; }
            public CancellationTokenSource Cancellation { get; } = new CancellationTokenSource();
            public Task? Task { get; set; }
        }

        private readonly object _Lock = new object();
        private readonly Dictionary<string, Session> _Sessions = new Dictionary<string, Session>();
        private bool _Disposed;

        /// <summary>
        /// The motion has to be present without a break for this duration before it counts as motion.
        /// </summary>
        public TimeSpan MinimalMotionDuration { get; set; } = TimeSpan.FromSeconds(1);

        /// <summary>
        /// The motion has to be absent for this duration before the motion counts as ended.
        /// </summary>
        public TimeSpan Cooldown { get; set; } = TimeSpan.FromSeconds(10);

        /// <summary>
        /// The time which is waited before a failed analysis is started again.
        /// </summary>
        public TimeSpan RestartDelay { get; set; } = TimeSpan.FromSeconds(10);

        /// <inheritdoc />
        public event EventHandler<MotionStateChangedEventArgs>? MotionStateChanged;

        /// <inheritdoc />
        public event EventHandler<MotionDetectionFailedEventArgs>? DetectionFailed;

        /// <summary>
        /// Analyzes the stream until the token is cancelled or an error occurs. Blocks the calling thread.
        /// </summary>
        /// <param name="streamUrl">The url of the stream.</param>
        /// <param name="reportObservation">Has to be called for every analyzed frame; the argument tells whether the frame shows motion.</param>
        /// <param name="cancellationToken">Is cancelled when the analysis has to end.</param>
        protected abstract void Analyze(string streamUrl, Action<bool> reportObservation, CancellationToken cancellationToken);

        /// <inheritdoc />
        public void StartDetection(string cameraId, string streamUrl)
        {
            lock (this._Lock)
            {
                ObjectDisposedException.ThrowIf(this._Disposed, this);
                if (this._Sessions.TryGetValue(cameraId, out Session? existing))
                {
                    if (existing.StreamUrl == streamUrl)
                    {
                        return;
                    }
                    this.StopDetection(cameraId);
                }
                Session session = new Session(streamUrl, new MotionStateMachine(this.MinimalMotionDuration, this.Cooldown));
                this._Sessions[cameraId] = session;
                session.Task = Task.Factory.StartNew(() => this.RunSession(cameraId, session), CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            }
        }

        /// <inheritdoc />
        public void StopDetection(string cameraId)
        {
            Session? session;
            bool motionWasActive;
            lock (this._Lock)
            {
                if (!this._Sessions.Remove(cameraId, out session))
                {
                    return;
                }
                session.Cancellation.Cancel();
                motionWasActive = session.StateMachine.MotionActive;
            }
            if (motionWasActive)
            {
                this.MotionStateChanged?.Invoke(this, new MotionStateChangedEventArgs(cameraId, false, DateTimeOffset.UtcNow));
            }
        }

        /// <inheritdoc />
        public bool IsDetecting(string cameraId)
        {
            lock (this._Lock)
            {
                return this._Sessions.ContainsKey(cameraId);
            }
        }

        /// <inheritdoc />
        public bool IsMotionDetected(string cameraId)
        {
            lock (this._Lock)
            {
                return this._Sessions.TryGetValue(cameraId, out Session? session) && session.StateMachine.MotionActive;
            }
        }

        private void RunSession(string cameraId, Session session)
        {
            CancellationToken token = session.Cancellation.Token;
            while (!token.IsCancellationRequested)
            {
                try
                {
                    this.Analyze(session.StreamUrl, motionPresent => this.Observe(cameraId, session, motionPresent), token);
                }
                catch (Exception exception) when (!token.IsCancellationRequested)
                {
                    this.DetectionFailed?.Invoke(this, new MotionDetectionFailedEventArgs(cameraId, exception));
                }
                catch (Exception) when (token.IsCancellationRequested)
                {
                    // the failure is a consequence of the stop
                }
                token.WaitHandle.WaitOne(this.RestartDelay);
            }
            session.Cancellation.Dispose();
        }

        private void Observe(string cameraId, Session session, bool motionPresent)
        {
            DateTimeOffset now = DateTimeOffset.UtcNow;
            MotionTransition transition;
            lock (this._Lock)
            {
                if (session.Cancellation.IsCancellationRequested)
                {
                    return;
                }
                transition = session.StateMachine.Update(now, motionPresent);
            }
            if (transition != MotionTransition.None)
            {
                this.MotionStateChanged?.Invoke(this, new MotionStateChangedEventArgs(cameraId, transition == MotionTransition.Started, now));
            }
        }

        /// <inheritdoc />
        public void Dispose()
        {
            List<string> cameraIds;
            lock (this._Lock)
            {
                if (this._Disposed)
                {
                    return;
                }
                this._Disposed = true;
                cameraIds = new List<string>(this._Sessions.Keys);
            }
            foreach (string cameraId in cameraIds)
            {
                this.StopDetection(cameraId);
            }
            GC.SuppressFinalize(this);
        }
    }
}
