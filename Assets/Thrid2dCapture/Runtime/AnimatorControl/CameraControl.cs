using UnityEngine;

namespace com.knight.thrid2dcapture
{
    public class CameraControl : MonoBehaviour
    {
        [HideInInspector] public Camera SrcCamera;
        [Range(0, 90f)] [InspectorName("摄像机角度")]public float UpAngle;
        [Range(1f, 12f)] public float Distance = 5f;
        [Range(0f, 10f)] public float CameraFowardDistance = 0f;
        [Range(0f, .5f)] [InspectorName("边框留白比例")] public float FramePadding = .05f;
        public int Width = 128, Height = 128;

        public void Start()
        {
            SrcCamera = Camera.main;
            if (SrcCamera) SrcCamera.orthographic = true;
        }

        public void Update()
        {
            SetCameraDirection();
            SetDistance();
        }

        #region Camera setting
        private void SetCameraDirection()
        {
            if (!SrcCamera) return;
            SrcCamera.transform.localEulerAngles = Vector3.zero;
            SrcCamera.transform.Rotate(Vector3.right, 90 - UpAngle);
        }

        private void SetDistance()
        {
            if (!SrcCamera) return;
            var angle = (90 - UpAngle) * Mathf.Deg2Rad;
            var localY = Distance * Mathf.Sin(angle);
            var localX = -Distance * Mathf.Cos(angle);

            var localPosition = new Vector3(0, localY, localX + CameraFowardDistance);
            SrcCamera.transform.position = localPosition + transform.position;
        }

        public bool FrameTarget(out CaptureFrameTransform frameTransform)
        {
            frameTransform = default;
            if (!SrcCamera) SrcCamera = Camera.main;
            if (!SrcCamera) return false;

            SrcCamera.orthographic = true;
            var renderers = GetComponentsInChildren<Renderer>();
            var hasBounds = false;
            var min = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            var max = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
            var cameraTransform = SrcCamera.transform;

            foreach (var targetRenderer in renderers)
            {
                if (!targetRenderer.enabled || !targetRenderer.gameObject.activeInHierarchy) continue;

                // A manually evaluated animation can move a skinned mesh while it is outside the
                // camera's previous bounds. Keep skinning active so bounds represents this frame.
                if (targetRenderer is SkinnedMeshRenderer skinnedRenderer)
                {
                    skinnedRenderer.updateWhenOffscreen = true;
                }

                var bounds = targetRenderer.bounds;
                var center = bounds.center;
                var extents = bounds.extents;
                for (var x = -1; x <= 1; x += 2)
                for (var y = -1; y <= 1; y += 2)
                for (var z = -1; z <= 1; z += 2)
                {
                    var corner = center + Vector3.Scale(extents, new Vector3(x, y, z));
                    var local = cameraTransform.InverseTransformPoint(corner);
                    min = Vector2.Min(min, local);
                    max = Vector2.Max(max, local);
                }
                hasBounds = true;
            }

            if (!hasBounds) return false;
            var localCenter = (min + max) * .5f;
            var size = max - min;
            var aspect = Height > 0 ? Width / (float)Height : SrcCamera.aspect;
            var orthographicSize = Mathf.Max(size.y * .5f, size.x * .5f / Mathf.Max(aspect, .0001f));
            orthographicSize *= 1f + Mathf.Max(0f, FramePadding);
            orthographicSize = Mathf.Max(orthographicSize, .0001f);

            SrcCamera.transform.position += cameraTransform.right * localCenter.x + cameraTransform.up * localCenter.y;
            SrcCamera.orthographicSize = orthographicSize;
            var targetLocal = cameraTransform.InverseTransformPoint(transform.position);
            frameTransform.OffsetX = -targetLocal.x;
            frameTransform.OffsetY = -targetLocal.y;
            frameTransform.OrthographicSize = orthographicSize;
            return true;
        }
        #endregion
    }
}
