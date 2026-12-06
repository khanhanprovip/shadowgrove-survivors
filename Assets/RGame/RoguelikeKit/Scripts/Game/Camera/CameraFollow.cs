#region

using UnityEngine;

#endregion

namespace RGame.RoguelikeKit
{
    public class CameraFollow : MonoBehaviour
    {
        public const float ReadabilityScale = 1.3f;
        public const int PresentationRevision = 1;

        [SerializeField] private PlayerSpawnChannelSO mPlayerSpawn;
        [SerializeField] private LevelAndCharacterSO mConfig;
        public float SmoothSpeed = 1f;

        private MapConfigSO _mMapConfigSo;
        private float mHalfHeight;
        private float mHalfWidth;
        private Transform mPlayer;
        private float logicalSize;

        public static float LogicalSize(Camera camera)
        {
            var follow = camera != null ? camera.GetComponent<CameraFollow>() : null;
            return follow != null && follow.logicalSize > 0 ? follow.logicalSize :
                camera != null ? ToLogicalOrthographicSize(camera.orthographicSize, camera) : 0;
        }

        public static void SetLogicalSize(Camera camera, float value)
        {
            if (camera != null && camera.TryGetComponent<CameraFollow>(out var follow))
                follow.logicalSize = value;
        }

        private void Start()
        {
            _mMapConfigSo = mConfig.SelectLevelSO.MapConfig;
            var mainCamera = Camera.main;
            logicalSize = mainCamera.orthographicSize;
            mainCamera.orthographicSize = ToDisplayOrthographicSize(mainCamera.orthographicSize, mainCamera);
            mHalfHeight = logicalSize;
            mHalfWidth = mainCamera.aspect * mHalfHeight;
        }

        public static float LogicalZoomMultiplier(Camera camera)
        {
            return camera != null && camera.GetComponent<CameraFollow>() != null
                ? ReadabilityScale
                : 1f;
        }

        public static float ToLogicalOrthographicSize(float displaySize, Camera camera)
        {
            return displaySize * LogicalZoomMultiplier(camera);
        }

        public static float ToDisplayOrthographicSize(float logicalSize, Camera camera)
        {
            return logicalSize / LogicalZoomMultiplier(camera);
        }

        private void FixedUpdate()
        {
            if (mPlayer == null) return;

            var targetPosition = new Vector3(mPlayer.position.x, mPlayer.position.y, transform.position.z);

            var smoothedPosition = Vector3.Lerp(transform.position, targetPosition, SmoothSpeed * Time.fixedDeltaTime);

            var clampedX = Mathf.Clamp(smoothedPosition.x, -_mMapConfigSo.Width / 2 + mHalfWidth + 5, _mMapConfigSo.Width / 2 - mHalfWidth - 5);
            var clampedY = Mathf.Clamp(smoothedPosition.y, -_mMapConfigSo.Height / 2 + mHalfHeight + 5, _mMapConfigSo.Height / 2 - mHalfHeight - 5);

            transform.position = new Vector3(clampedX, clampedY, smoothedPosition.z);
        }

        private void OnEnable()
        {
            mPlayerSpawn.RegisterListener(OnPlayerSpawn);
        }

        private void OnDisable()
        {
            mPlayerSpawn.UnregisterListener(OnPlayerSpawn);
        }

        private void OnPlayerSpawn(Player _player)
        {
            mPlayer = _player.transform;
        }
    }
}
