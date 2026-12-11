using UnityEngine;

namespace Metaloc.VPS
{
    /// <summary>
    /// All runtime-configurable parameters for the Metaloc VPS service.
    /// Create via Assets → Create → Metaloc → VPS Config, then assign to MetalocVPSManager.
    /// </summary>
    [CreateAssetMenu(menuName = "Metaloc/VPS Config", fileName = "MetalocVPSConfig")]
    public class MetalocVPSConfig : ScriptableObject
    {
        [Header("Server Endpoints")]
        [Tooltip("Full URL for the standard VPS single-image endpoint")]
        public string vpsApiUrl = "https://vps.zybervision.cn/wayzoom/v1.2/vps/single";

        [Tooltip("Full URL for the QR-code assisted VPS endpoint")]
        public string qrcodeApiUrl = "https://vps.zybervision.cn/wayzoom/v1.2/vps/single/qrcode";

        [Tooltip("Full URL for the stereo (dual-eye, gravity + rig) VPS endpoint. Used only when useStereo = true.")]
        public string stereoApiUrl = "https://vps.zybervision.cn/wayzoom/v1.2/vps/stereo";

        [Header("Authentication")]
        [Tooltip("Bearer token for Authorization header")]
        public string authToken = "Bearer <your_token_here>";

        [Tooltip("Cookie header value (leave empty if not required)")]
        public string cookieHeader = "";

        [Header("Map")]
        [Tooltip("Map identifier registered on the Metaloc VPS server")]
        public string mapName = "your_map_name";

        [Header("Request Parameters")]
        [Tooltip("Device type identifier sent to VPS server (4 = XREAL Ultra)")]
        public int deviceType = 4;

        [Tooltip("Map orientation (1 = landscape capture, 2 = portrait capture)")]
        public int mapOrientation = 2;

        [Header("Localization Triggers")]
        [Tooltip("Time interval (seconds) between VPS requests during cold start (before first localization)")]
        public float coldStartIntervalSeconds = 5f;

        [Tooltip("Accumulated VIO displacement (metres) before a hot-start VPS request fires")]
        public float displacementTriggerThreshold = 5f;

        [Tooltip("Maximum time (seconds) between successful VPS updates during hot-start")]
        public float maxTimeBetweenVPS = 60f;

        [Tooltip("Minimum score to accept a VPS result during hot start. Applies to all four server paths (4DoF gravity / 6DoF no-prior, mono / stereo) since server returns unified 4-factor confidence as of 2026-11-04.")]
        [Range(0f, 1f)]
        public float scoreThreshold = 0.75f;

        [Tooltip("Minimum score to accept the FIRST mono VPS result (cold start). Stricter than scoreThreshold because Posidon cannot cross-validate the first observation. Used for mono path only — stereo uses stereoColdStartScoreThreshold.")]
        [Range(0f, 1f)]
        public float coldStartScoreThreshold = 0.80f;

        [Tooltip("Minimum score to accept the FIRST stereo VPS result (cold start). Looser than mono because stereo baseline + FOV complementarity makes confidence naturally higher.")]
        [Range(0f, 1f)]
        public float stereoColdStartScoreThreshold = 0.75f;

        [Header("Camera")]
        [Tooltip("Enable stereo (dual-eye, gravity + rig) VPS mode. When true, Localize requests both eyes to /vps/stereo. Target eye intrinsics is ignored — body is always the left eye.")]
        public bool useStereo = false;

        [Tooltip("Force the high-accuracy 'super' pipeline during hot start. Cold start uses super by default (see forceNormalOnColdStart). Posidon has no cross-validation for the first fix, so cold-start accuracy is critical — especially in low-texture / repetitive-structure scenes. Hot start uses the low-latency 'normal' pipeline by default; tick this to force super even after localized.")]
        public bool useSuper = false;

        [Tooltip("Escape hatch: downgrade cold start from 'super' to 'normal'. Default false (cold start = super). Flip on only when the server's super throughput is saturated, under weak network, or during debugging — the first fix may lose accuracy and Posidon cannot cross-validate it.")]
        public bool forceNormalOnColdStart = false;

        [Tooltip("Which grayscale camera to use for mono VPS image capture. Ignored when useStereo = true.")]
        public TargetEye targetEye = TargetEye.Right;

        [Tooltip("Apply lens undistortion before sending the image to the server")]
        public bool enableUndistortion = true;

        [Header("Gyro Stability Gate")]
        [Tooltip("Angular velocity magnitude (rad/s) below which the device is considered stable")]
        public float gyroStabilityThreshold = 0.35f;

        [Tooltip("Number of consecutive stable gyro frames required before firing a request")]
        public int gyroStableFrameCount = 5;
    }

    public enum TargetEye { Left, Right }
}
