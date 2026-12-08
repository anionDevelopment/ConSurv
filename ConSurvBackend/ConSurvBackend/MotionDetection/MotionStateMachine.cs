using System;

namespace ConSurvBackend.Core.MotionDetection
{
    public enum MotionTransition
    {
        None,
        Started,
        Ended,
    }

    /// <summary>
    /// Turns a sequence of "motion is present"-observations into events with a hysteresis, so that one movement is one event:
    /// the motion starts when it was present without a break for the minimal duration and ends when it was absent for the cool-down.
    /// </summary>
    public sealed class MotionStateMachine
    {
        private readonly TimeSpan _MinimalMotionDuration;
        private readonly TimeSpan _Cooldown;
        private DateTimeOffset? _FirstMotion;
        private DateTimeOffset _LastMotion;

        public MotionStateMachine(TimeSpan minimalMotionDuration, TimeSpan cooldown)
        {
            this._MinimalMotionDuration = minimalMotionDuration;
            this._Cooldown = cooldown;
        }

        public bool MotionActive { get; private set; }

        /// <param name="now">The time of the observation.</param>
        /// <param name="motionPresent">Whether the observation shows motion.</param>
        /// <returns>The transition which was caused by the observation.</returns>
        public MotionTransition Update(DateTimeOffset now, bool motionPresent)
        {
            if (!this.MotionActive)
            {
                if (!motionPresent)
                {
                    this._FirstMotion = null;
                    return MotionTransition.None;
                }
                this._FirstMotion ??= now;
                if (now - this._FirstMotion.Value >= this._MinimalMotionDuration)
                {
                    this.MotionActive = true;
                    this._LastMotion = now;
                    return MotionTransition.Started;
                }
                return MotionTransition.None;
            }
            if (motionPresent)
            {
                this._LastMotion = now;
                return MotionTransition.None;
            }
            if (now - this._LastMotion >= this._Cooldown)
            {
                this.MotionActive = false;
                this._FirstMotion = null;
                return MotionTransition.Ended;
            }
            return MotionTransition.None;
        }
    }
}
