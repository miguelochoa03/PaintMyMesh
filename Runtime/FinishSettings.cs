using System;
using System.Collections.Generic;
using UnityEngine;

namespace PaintMyMesh
{
    /// <summary>One color patch on a finish, mixed with the others by weight.</summary>
    [Serializable]
    public struct FinishColor
    {
        public Color color;
        [Range(0f, 4f)] public float weight;

        public static FinishColor Make(Color color, float weight)
        {
            return new FinishColor { color = color, weight = weight };
        }
    }

    /// <summary>A picture the user places on a slot, such as freckles.</summary>
    [Serializable]
    public class FinishImage
    {
        public const int Max = 8;

        public Texture2D image;
        public Vector2 place;
        public float size;
        public float rotation;
        [Range(0f, 1f)] public float opacity;
        public int plane;

        public static FinishImage Make(bool hasUvs, Bounds bounds)
        {
            return new FinishImage
            {
                place = hasUvs ? new Vector2(0.5f, 0.5f) : new Vector2(bounds.center.x, bounds.center.y),
                size = hasUvs ? 0.2f : Mathf.Max(0.05f, bounds.size.magnitude * 0.08f),
                opacity = 1f
            };
        }

        public FinishImage Copy()
        {
            return new FinishImage
            {
                image = image,
                place = place,
                size = size,
                rotation = rotation,
                opacity = opacity,
                plane = plane
            };
        }
    }

    /// <summary>The controls on one slot. Every slot has this same set.</summary>
    [Serializable]
    public class FinishSettings
    {
        public List<FinishColor> colors = new List<FinishColor>();
        public List<FinishImage> images = new List<FinishImage>();
        [Range(1f, 40f)] public float variationSize = 6f;
        [Range(0f, 1f)] public float roughness = 0.5f;
        [Range(0f, 1f)] public float metallic = 0f;
        [Range(1f, 120f)] public float grainSize = 24f;
        [Range(0f, 1f)] public float grainStrength = 0f;
        [Range(1f, 160f)] public float fineSize = 80f;
        [Range(0f, 1f)] public float fineStrength = 0f;
        [Range(0f, 1f)] public float oil = 0f;
        [Range(0f, 1f)] public float translucency = 0f;
        [Range(0f, 1f)] public float creases = 0f;
        [Range(0f, 1f)] public float edgeLight = 0f;
        [Range(0f, 1f)] public float edgeRough = 0f;

        public FinishSettings Clone()
        {
            var copy = new FinishSettings
            {
                colors = colors != null ? new List<FinishColor>(colors) : new List<FinishColor>(),
                images = CopyImages(images),
                variationSize = variationSize,
                roughness = roughness,
                metallic = metallic,
                grainSize = grainSize,
                grainStrength = grainStrength,
                fineSize = fineSize,
                fineStrength = fineStrength,
                oil = oil,
                translucency = translucency,
                creases = creases,
                edgeLight = edgeLight,
                edgeRough = edgeRough
            };
            return copy;
        }

        static List<FinishImage> CopyImages(List<FinishImage> source)
        {
            var copy = new List<FinishImage>();
            if (source == null)
                return copy;

            for (int i = 0; i < source.Count; i++)
            {
                if (source[i] != null)
                    copy.Add(source[i].Copy());
            }

            return copy;
        }

        public static FinishSettings Blank()
        {
            var settings = new FinishSettings();
            settings.colors = new List<FinishColor>();
            settings.images = new List<FinishImage>();
            settings.roughness = 0.5f;
            return settings;
        }

        public static void Reset(FinishSettings settings)
        {
            if (settings == null)
                return;

            if (settings.colors == null)
                settings.colors = new List<FinishColor>();
            else
                settings.colors.Clear();

            if (settings.images == null)
                settings.images = new List<FinishImage>();
            else
                settings.images.Clear();

            settings.variationSize = 6f;
            settings.roughness = 0.5f;
            settings.metallic = 0f;
            settings.grainSize = 24f;
            settings.grainStrength = 0f;
            settings.fineSize = 80f;
            settings.fineStrength = 0f;
            settings.oil = 0f;
            settings.translucency = 0f;
            settings.creases = 0f;
            settings.edgeLight = 0f;
            settings.edgeRough = 0f;
        }

        public static FinishSettings Create(string slotName)
        {
            var settings = new FinishSettings();
            switch (FinishNames.Guess(slotName))
            {
                case FinishKind.Skin:
                    settings.colors.Add(FinishColor.Make(new Color(0.76f, 0.58f, 0.47f), 1f));
                    settings.colors.Add(FinishColor.Make(new Color(0.62f, 0.32f, 0.28f), 0.45f));
                    settings.colors.Add(FinishColor.Make(new Color(0.84f, 0.68f, 0.56f), 0.35f));
                    settings.variationSize = 6f;
                    settings.roughness = 0.55f;
                    settings.grainSize = 18f;
                    settings.grainStrength = 0.35f;
                    settings.fineSize = 72f;
                    settings.fineStrength = 0.55f;
                    settings.oil = 0.12f;
                    settings.translucency = 0.35f;
                    settings.creases = 0.4f;
                    break;
                case FinishKind.Eyes:
                    settings.colors.Add(FinishColor.Make(new Color(0.08f, 0.05f, 0.04f), 1f));
                    settings.roughness = 0.12f;
                    settings.oil = 0.65f;
                    break;
                case FinishKind.Mouth:
                    settings.colors.Add(FinishColor.Make(new Color(0.36f, 0.09f, 0.08f), 1f));
                    settings.colors.Add(FinishColor.Make(new Color(0.18f, 0.04f, 0.04f), 0.4f));
                    settings.variationSize = 4f;
                    settings.roughness = 0.22f;
                    settings.oil = 0.7f;
                    settings.creases = 0.25f;
                    break;
                case FinishKind.Cloth:
                    settings.colors.Add(FinishColor.Make(new Color(0.30f, 0.34f, 0.42f), 1f));
                    settings.roughness = 0.72f;
                    settings.grainSize = 28f;
                    settings.grainStrength = 0.6f;
                    break;
                case FinishKind.Metal:
                    settings.colors.Add(FinishColor.Make(new Color(0.62f, 0.64f, 0.66f), 1f));
                    settings.colors.Add(FinishColor.Make(new Color(0.32f, 0.28f, 0.24f), 0.25f));
                    settings.roughness = 0.4f;
                    settings.metallic = 1f;
                    settings.creases = 0.45f;
                    settings.edgeLight = 0.35f;
                    settings.edgeRough = 0.4f;
                    break;
                default:
                    settings.colors.Add(FinishColor.Make(new Color(0.62f, 0.62f, 0.62f), 1f));
                    break;
            }

            return settings;
        }
    }
}
