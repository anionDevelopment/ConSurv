using ConSurvBackend.Core.Model.SpecialFunctions.ONVIF.Commands;
using ConSurvBackend.Core.Model.SpecialFunctions.ONVIF.MoveDirections;
using ConSurvBackend.Core.Model.SpecialFunctions.ONVIF.ZoomDirections;
using Onvif.Core.Client.Camera;
using Onvif.Core.Client.Common;
using GRYLibrary.Core.Exceptions;
using System;
using System.Linq;
using OnvifCamera = Onvif.Core.Client.Camera.Camera;

namespace ConSurvBackend.Core.Misc
{
    /// <summary>
    /// Visitor that executes ONVIF commands (e.g. zoom, move) on a specific camera via the ONVIF protocol.
    /// </summary>
    internal class RunONVIFCommandVisitor : IONVIFCommandVisitor<(bool, Exception?)>
    {
        /// <summary>
        /// The part of the half range of an axis by which one command moves the camera. The range is the one which the camera reports for the
        /// relative movement, because it depends on the camera: many cameras use the normalized range from -1 to 1 (so one command moves by 0.1),
        /// but for example the Tapo C200 uses degrees from -170 to 170 for panning (so one command pans by 17 degrees).
        /// </summary>
        private const float StepFraction = 0.1f;

        private readonly Model.Base.Camera _Camera;

        /// <summary>
        /// Initializes a new instance of <see cref="RunONVIFCommandVisitor"/> for the given camera.
        /// </summary>
        /// <param name="camera">The camera on which ONVIF commands are executed.</param>
        public RunONVIFCommandVisitor(Model.Base.Camera camera)
        {
            this._Camera = camera;
        }

        /// <inheritdoc />
        public (bool, Exception?) Handle(Zoom zoom)
        {
            try
            {
                OnvifCamera onvifCamera = this.GetOnvifCamera();
                Space1DDescription space = GetPTZNode(onvifCamera).SupportedPTZSpaces.RelativeZoomTranslationSpace?.FirstOrDefault()
                    ?? throw new BadRequestException($"Camera '{this._Camera.Name}' does not support zooming via ONVIF.");
                float direction = zoom.ZoomDirection.Accept(new ZoomDirectionVisitor());
                var vector = new PTZVector { Zoom = new Vector1D { x = direction * GetStep(space.XRange), space = space.URI } };
                onvifCamera.Ptz.RelativeMoveAsync(onvifCamera.Profile.token, vector, null).GetAwaiter().GetResult();
                return (true, null);
            }
            catch (Exception exception)
            {
                return (false, exception);
            }
        }

        /// <inheritdoc />
        public (bool, Exception?) Handle(Move move)
        {
            try
            {
                OnvifCamera onvifCamera = this.GetOnvifCamera();
                Space2DDescription space = GetPTZNode(onvifCamera).SupportedPTZSpaces.RelativePanTiltTranslationSpace?.FirstOrDefault()
                    ?? throw new BadRequestException($"Camera '{this._Camera.Name}' does not support panning and tilting via ONVIF.");
                (float directionX, float directionY) = move.MoveDirection.Accept(new PanTiltDirectionVisitor());
                var vector = new PTZVector { PanTilt = new Vector2D { x = directionX * GetStep(space.XRange), y = directionY * GetStep(space.YRange), space = space.URI } };
                onvifCamera.Ptz.RelativeMoveAsync(onvifCamera.Profile.token, vector, null).GetAwaiter().GetResult();
                return (true, null);
            }
            catch (Exception exception)
            {
                return (false, exception);
            }
        }

        private OnvifCamera GetOnvifCamera()
        {
            var info = this._Camera.VideoInformation;
            var account = new Account(GetONVIFHost(info.ONVIFUrl!), info.ONVIFUsername!, info.ONVIFPassword!);
            Exception? connectionError = null;
            return OnvifCamera.CreateAsync(account, exception => connectionError = exception).GetAwaiter().GetResult()
                ?? throw new InvalidOperationException($"Could not connect to ONVIF camera {this._Camera}", connectionError);
        }

        /// <summary>
        /// Returns the PTZ-node of the profile which Onvif.Core uses, which describes the ranges in which the camera can be moved.
        /// </summary>
        private static PTZNode GetPTZNode(OnvifCamera onvifCamera)
        {
            return onvifCamera.Ptz.GetNodeAsync(onvifCamera.Profile.PTZConfiguration.NodeToken).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Returns the distance by which one command moves the camera along an axis with the given range, see <see cref="StepFraction"/>.
        /// </summary>
        internal static float GetStep(FloatRange range)
        {
            return (range.Max - range.Min) / 2 * StepFraction;
        }

        /// <summary>
        /// Returns the host (including the port if the url contains one) of the ONVIF-url of a camera, for example "192.168.1.10:2020" for
        /// "http://192.168.1.10:2020". Onvif.Core expects only the host and always requests "http://&lt;host&gt;/onvif/device_service", so only the host
        /// and the port of the url are used.
        /// </summary>
        /// <exception cref="ArgumentException">If <paramref name="onvifUrl"/> is not an absolute url with the scheme "http".</exception>
        internal static string GetONVIFHost(string onvifUrl)
        {
            if (Uri.TryCreate(onvifUrl, UriKind.Absolute, out Uri? uri) && uri.Scheme == Uri.UriSchemeHttp)
            {
                return uri.Authority;
            }
            throw new ArgumentException($"The ONVIF-url '{onvifUrl}' is not an absolute url with the scheme \"http\".", nameof(onvifUrl));
        }

        /// <summary>Returns the direction of a movement per axis: a positive x pans to the right, a positive y tilts upward.</summary>
        private sealed class PanTiltDirectionVisitor : IMoveDirectionVisitor<(float x, float y)>
        {
            public (float x, float y) Handle(MoveUp _) => (0f, 1f);
            public (float x, float y) Handle(MoveDown _) => (0f, -1f);
            public (float x, float y) Handle(MoveLeft _) => (-1f, 0f);
            public (float x, float y) Handle(MoveRight _) => (1f, 0f);
        }

        private sealed class ZoomDirectionVisitor : IZoomDirectionVisitor<float>
        {
            public float Handle(ZoomIn _) => 1f;
            public float Handle(ZoomOut _) => -1f;
        }
    }
}
