using UnityEngine;
using System.IO;


#if UNITY_EDITOR
using UnityEditor;
#endif

namespace com.knight.thrid2dcapture
{
    [RequireComponent(typeof(ScreenShoot))]
    [RequireComponent(typeof(CameraControl))]
    public class EasyCapture : MonoBehaviour, IWatcher
    {
        public Vector2 Size;
        public ScreenShoot Shoot;
        public CameraControl CameraControl;

        public int FramePerSecond = 30;
        public float During = 1f;

        private bool _isFinished = false;
        private bool _isRunning = false;
        private bool _isOver = false;
        private bool _hasCapture = false;
        private int _index = 0;
        private float _timeInterval = 0;
        private float _nextTime = 0;
        private int _lastIndex;

        public void Start()
        {
            CameraControl = GetComponent<CameraControl>();
            Shoot = GetComponent<ScreenShoot>();
            Shoot.Size = Size;
        }

        public void Update()
        {
            if (Time.time < _nextTime) return;
            _nextTime = Time.time + _timeInterval;
            _hasCapture = true;
        }

        public void LateUpdate()
        {
            if (_isFinished)
            {
                RunFinished();
                return;
            }

            if (!_isRunning) return;
            if (!_hasCapture) return;

            Shoot.OutputShoot("", gameObject.name, "", _index++);
            _isFinished = _index == _lastIndex;
            _hasCapture = false;
        }

        public void StartCatch()
        {
            _isRunning = true;
            _isFinished = false;
            _index = 0;
            _isOver = false;
            _timeInterval = 1 / FramePerSecond;
            _lastIndex = Mathf.FloorToInt(FramePerSecond * During);
        }

        private void RunFinished()
        {
            if (_isOver) return;
#if UNITY_EDITOR
            AssetDatabase.Refresh();
            CreateTextureArray();
            CreateAnimation();
            AssetDatabase.Refresh();
            EditorApplication.isPlaying = false;
#endif
            Debug.Log("EasyCapture finished, Creating Clip");

            _isOver = true;
        }

#if UNITY_EDITOR
        private void CreateTextureArray()
        {
            var baseColorArray = new Texture2DArray((int)Size.x, (int)Size.y, _lastIndex, TextureFormat.DXT5, false);
            var maskArray = new Texture2DArray((int)Size.x, (int)Size.y, _lastIndex, TextureFormat.DXT1, false);

            for (var i = 0; i < _lastIndex; ++i)
            {
                var baseColorName = Path.Combine(Shoot.SavePath, $"{name}_{i}.png");
                var maskName = Path.Combine(Shoot.SavePath, $"{name}_{i}_mask.png");
                var baseColorTex = AssetDatabase.LoadAssetAtPath<Texture2D>(baseColorName);
                var maskTex = AssetDatabase.LoadAssetAtPath<Texture2D>(maskName);

                if (!baseColorTex || !maskTex)
                {
                    throw new FileNotFoundException($"No Texture Found {baseColorName} or {maskName}");
                }

                Graphics.CopyTexture(baseColorTex, 0, 0, baseColorArray, i, 0);
                Graphics.CopyTexture(maskTex, 0, 0, maskArray, i, 0);
            }

            baseColorArray.Apply();
            maskArray.Apply();

            var baseColorArrayPath = Path.Combine(Shoot.SavePath, $"{name}_BaseColorArray.asset");
            var maskArrayPath = Path.Combine(Shoot.SavePath, $"{name}_maskArray.asset");

            AssetDatabase.CreateAsset(baseColorArray, baseColorArrayPath);
            AssetDatabase.CreateAsset(maskArray, maskArrayPath);
        }

        private void CreateAnimation()
        {
            var clipPath = Path.Combine(Shoot.AssetRootPath, $"{name}.anim");
            var kfArray = new Keyframe[_lastIndex];

            for (var i = 0; i < _lastIndex; ++i)
            {
                kfArray[i] = new Keyframe()
                {
                    time = FramePerSecond / (float)i,
                    value = i
                };
            }

            var clip = new AnimationClip()
            {
                name = gameObject.name,
                frameRate = FramePerSecond
            };
            var curve = new AnimationCurve(kfArray);
            clip.SetCurve("", typeof(Renderer), "material._ArrayIndex", curve);

            AssetDatabase.CreateAsset(clip, clipPath);
        }
#endif
    }
}