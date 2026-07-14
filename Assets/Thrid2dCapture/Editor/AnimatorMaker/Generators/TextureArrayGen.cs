using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace com.knight.thrid2dcapture
{
    public class TextureArrayGen
    {
        private static readonly RotateType[] _ROT_TYPES = (RotateType[])System.Enum.GetValues(typeof(RotateType));
        private string _charName;
        private string _srcPath;
        private GenJson _srcJson;
        private CustomGen _cutomGen;
        public TextureArrayGen(GenJson json, CustomGen gen)
        {
            _charName = json.CharName;
            _srcPath = Path.Combine(json.BasePath, json.CharName);
            _srcJson = json;
            _cutomGen = gen;
        }

        public void GenAllAnimTextureArray()
        {
            var json = _srcJson;
            foreach (var actionJson in json.SingleActionJsons)
            {
                GenSimgleAnimTextureArray(actionJson);
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private void GenSimgleAnimTextureArray(SingleActionJson actionJson)
        {
            var actionPath = Path.Combine(_srcPath, actionJson.AnimName);

            //SetTextureReadWriteEnable(actionPath);
            var count = actionJson.FrameCount;
            var arrayDepth = count * (_ROT_TYPES.Length - 1);
            var baseColorTextures = new Texture2D[arrayDepth];
            var maskTextures = new Texture2D[arrayDepth];

            foreach (var rotateType in _ROT_TYPES)
            {
                if (rotateType == RotateType.End) continue;
                for (var i = 0; i < count; ++i)
                {
                    var baseColorName = Path.Combine(actionPath, $"{rotateType}_{i}.png");
                    var maskName = Path.Combine(actionPath, $"{rotateType}_{i}_mask.png");
                    var baseColorTex = AssetDatabase.LoadAssetAtPath<Texture2D>(baseColorName);
                    var maskTex = AssetDatabase.LoadAssetAtPath<Texture2D>(maskName);

                    if (!baseColorTex || !maskTex)
                    {
                        throw new FileNotFoundException($"No Texture Found {baseColorName} or {maskName}");
                    }

                    var arrayIndex = i + ((int)rotateType * count);
                    baseColorTextures[arrayIndex] = baseColorTex;
                    maskTextures[arrayIndex] = maskTex;
                }
            }

            var baseColorArray = CreateTextureArray(baseColorTextures, $"{actionJson.AnimName} base color");
            var maskArray = CreateTextureArray(maskTextures, $"{actionJson.AnimName} mask");

            var baseColorArrayPath = actionJson.BaseColorTextureArrayPath;
            var maskArrayPath = actionJson.MaskTextureArrayPath;

            AssetDatabase.CreateAsset(baseColorArray, baseColorArrayPath);
            AssetDatabase.CreateAsset(maskArray, maskArrayPath);
        }

        private static Texture2DArray CreateTextureArray(Texture2D[] sourceTextures, string textureGroupName)
        {
            var firstTexture = sourceTextures[0];
            var width = firstTexture.width;
            var height = firstTexture.height;
            var graphicsFormat = firstTexture.graphicsFormat;
            var canCopyDirectly = true;

            for (var i = 1; i < sourceTextures.Length; ++i)
            {
                var texture = sourceTextures[i];
                if (texture.width != width || texture.height != height || texture.graphicsFormat != graphicsFormat)
                {
                    canCopyDirectly = false;
                    break;
                }
            }

            if (canCopyDirectly)
            {
                var textureArray = new Texture2DArray(width, height, sourceTextures.Length, graphicsFormat, TextureCreationFlags.None);
                for (var i = 0; i < sourceTextures.Length; ++i)
                {
                    Graphics.CopyTexture(sourceTextures[i], 0, 0, textureArray, i, 0);
                }

                textureArray.Apply();
                return textureArray;
            }

            Debug.LogWarning(
                $"{textureGroupName} contains textures with different sizes or formats. " +
                $"They will be converted to {width}x{height} RGBA32 before creating the texture array.");

            var convertedArray = new Texture2DArray(width, height, sourceTextures.Length, TextureFormat.RGBA32, false);
            for (var i = 0; i < sourceTextures.Length; ++i)
            {
                CopyTextureWithConversion(sourceTextures[i], convertedArray, i, width, height);
            }

            convertedArray.Apply(false, true);
            return convertedArray;
        }

        private static void CopyTextureWithConversion(Texture2D source, Texture2DArray destination, int destinationIndex,
            int width, int height)
        {
            var temporary = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32,
                RenderTextureReadWrite.Default);
            var previousActive = RenderTexture.active;
            Texture2D readableTexture = null;

            try
            {
                Graphics.Blit(source, temporary);
                RenderTexture.active = temporary;

                readableTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
                readableTexture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                readableTexture.Apply();
                destination.SetPixels32(readableTexture.GetPixels32(), destinationIndex, 0);
            }
            finally
            {
                RenderTexture.active = previousActive;
                if (readableTexture)
                {
                    Object.DestroyImmediate(readableTexture);
                }

                RenderTexture.ReleaseTemporary(temporary);
            }
        }

        private static void SetTextureReadWriteEnable(string path)
        {
            var files = Directory.GetFiles(path, "*.png");
            var count = 0;
            foreach (var file in files)
            {
                var texPath = file[file.LastIndexOf("Assets")..];
                var importer = AssetImporter.GetAtPath(texPath) as TextureImporter;

                if (!importer)
                {
                    throw new FileNotFoundException($"No Texture Importer Found {texPath}");
                }
                ++count;

                importer.isReadable = true;

                EditorUtility.SetDirty(importer);
                importer.SaveAndReimport();
            }

            AssetDatabase.Refresh();

            Debug.Log($"重新加载了{count}个图片");
        }
    }
}
