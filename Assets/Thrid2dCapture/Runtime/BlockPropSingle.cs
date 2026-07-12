using UnityEngine;

namespace com.knight.thrid2dcapture
{
    public class BlockPropSingle : StateMachineBehaviour
    {
        public const string BaseColorArrayProp = "_BaseColorArray";
        public const string MaskArrayProp = "_MaskArray";
        public const string AnimCountProp = "_AnimationCount";
        public const string RotateIndex = "_RotateIndex";
        public const string RotateParam = "RotateParam";

        public Texture2DArray ColorArray;
        public Texture2DArray MaskArray;
        public int AnimCount;
        public CaptureFrameTransform[] FrameTransforms;

        private MaterialPropertyBlock _propBlock;
        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            _propBlock ??= new MaterialPropertyBlock();

            var renderer = FindSubRenderer(animator);
            if (!renderer) return;
            renderer.GetPropertyBlock(_propBlock);
            _propBlock.SetTexture(BaseColorArrayProp, ColorArray);
            _propBlock.SetTexture(MaskArrayProp, MaskArray);
            _propBlock.SetFloat(AnimCountProp, AnimCount);
            renderer.SetPropertyBlock(_propBlock);
        }

        public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            var rotateParamValue = animator.GetInteger(RotateParam);

            var renderer = FindSubRenderer(animator);
            if (!renderer) return;
            renderer.GetPropertyBlock(_propBlock);
            _propBlock.SetFloat(RotateIndex, rotateParamValue);
            renderer.SetPropertyBlock(_propBlock);

            ApplyFrameTransform(animator, renderer, stateInfo, rotateParamValue);
        }

        private void ApplyFrameTransform(Animator animator, Renderer renderer, AnimatorStateInfo stateInfo, int rotateIndex)
        {
            if (FrameTransforms == null || FrameTransforms.Length == 0 || AnimCount <= 0) return;
            var normalizedTime = stateInfo.loop
                ? stateInfo.normalizedTime - Mathf.Floor(stateInfo.normalizedTime)
                : Mathf.Clamp01(stateInfo.normalizedTime);
            var frame = Mathf.Clamp(Mathf.FloorToInt(normalizedTime * AnimCount), 0, AnimCount - 1);
            var index = Mathf.Clamp(rotateIndex, 0, (int)RotateType.End - 1) * AnimCount + frame;
            if (index >= FrameTransforms.Length) return;

            var value = FrameTransforms[index];
            var target = renderer.transform;
            target.localPosition = new Vector3(value.OffsetX, value.OffsetY, target.localPosition.z);
            var aspect = animator.TryGetComponent<CameraControl>(out var cameraControl) && cameraControl.Height > 0
                ? cameraControl.Width / (float)cameraControl.Height
                : 1f;
            target.localScale = new Vector3(value.OrthographicSize * 2f * aspect, value.OrthographicSize * 2f, 1f);
        }

        private static Renderer FindSubRenderer(Animator animator)
        {
            var renderers = animator.GetComponentsInChildren<Renderer>();
            foreach (var renderer in renderers)
                if (renderer.name == "SubRenderer") return renderer;
            return renderers.Length > 0 ? renderers[0] : null;
        }
    }
}
