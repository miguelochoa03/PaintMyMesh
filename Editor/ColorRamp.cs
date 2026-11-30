using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace PaintMyMesh
{
    /// <summary>Stores each finish color in its own texel. The shader mixes them by weight.</summary>
    public static class ColorRamp
    {
        const int MaxColors = 32;

        public static Texture2D Build(string path, List<FinishColor> colors)
        {
            int width = Mathf.Clamp(colors != null ? colors.Count : 0, 1, MaxColors);
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture != null && (texture.width != width || !texture.isReadable))
            {
                AssetDatabase.DeleteAsset(path);
                texture = null;
            }

            if (texture == null)
            {
                texture = new Texture2D(width, 1, TextureFormat.RGBA32, false, false);
                texture.wrapMode = TextureWrapMode.Clamp;
                texture.filterMode = FilterMode.Point;
                AssetDatabase.CreateAsset(texture, path);
            }

            Fill(texture, colors, width);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Point;
            texture.Apply(false, false);
            EditorUtility.SetDirty(texture);
            return texture;
        }

        static void Fill(Texture2D texture, List<FinishColor> colors, int width)
        {
            if (colors == null || colors.Count == 0)
            {
                texture.SetPixel(0, 0, new Color(0.62f, 0.62f, 0.62f, 1f));
                return;
            }

            float maxWeight = 0.001f;
            for (int i = 0; i < width; i++)
                maxWeight = Mathf.Max(maxWeight, colors[i].weight);

            for (int i = 0; i < width; i++)
            {
                Color color = colors[i].color;
                color.a = Mathf.Max(0.001f, colors[i].weight) / maxWeight;
                texture.SetPixel(i, 0, color);
            }
        }
    }
}
