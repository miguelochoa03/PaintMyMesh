using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace PaintMyMesh
{
    /// <summary>Packs the pictures on one slot into the array the finish shader samples.</summary>
    public static class ImageSet
    {
        const int Size = 256;

        public static Texture2DArray Build(string path, List<FinishImage> images)
        {
            int count = images != null ? Mathf.Min(images.Count, FinishImage.Max) : 0;
            if (count == 0)
                return null;

            string signature = Signature(images, count);
            Texture2DArray existing = AssetDatabase.LoadAssetAtPath<Texture2DArray>(path);
            if (existing != null && existing.depth == count && SessionState.GetString(path, "") == signature)
                return existing;

            if (existing != null)
                AssetDatabase.DeleteAsset(path);

            var array = new Texture2DArray(Size, Size, count, TextureFormat.RGBA32, false, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            for (int i = 0; i < count; i++)
            {
                Texture2D source = images[i].image;
                Color[] pixels = source != null ? Read(source) : Clear();
                array.SetPixels(pixels, i);
            }

            array.Apply(false, false);
            AssetDatabase.CreateAsset(array, path);
            SessionState.SetString(path, signature);
            return array;
        }

        static string Signature(List<FinishImage> images, int count)
        {
            var builder = new StringBuilder();
            for (int i = 0; i < count; i++)
            {
                Texture2D source = images[i].image;
                builder.Append(source != null ? EntityId.ToULong(source.GetEntityId()).ToString() : "0");
                builder.Append(',');
            }

            return builder.ToString();
        }

        static Color[] Read(Texture source)
        {
            RenderTexture target = RenderTexture.GetTemporary(Size, Size, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(source, target);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            var copy = new Texture2D(Size, Size, TextureFormat.RGBA32, false, false);
            copy.ReadPixels(new Rect(0f, 0f, Size, Size), 0, 0);
            copy.Apply(false, false);
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            Color[] pixels = copy.GetPixels();
            UnityEngine.Object.DestroyImmediate(copy);
            return pixels;
        }

        static Color[] Clear()
        {
            return new Color[Size * Size];
        }
    }
}
