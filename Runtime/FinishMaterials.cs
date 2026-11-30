using UnityEngine;

namespace PaintMyMesh
{
    /// <summary>Writes a slot's finish onto a material.</summary>
    public static class FinishMaterials
    {
        public const string ShaderName = "PaintMyMesh/Finish";
        public const string PorePath = "Packages/com.mmelooch.paintmymesh/Textures/PoreDetail.bmp";

        static readonly int Roughness = Shader.PropertyToID("_Roughness");
        static readonly int Metallic = Shader.PropertyToID("_Metallic");
        static readonly int VariationSize = Shader.PropertyToID("_VariationSize");
        static readonly int GrainSize = Shader.PropertyToID("_GrainSize");
        static readonly int GrainStrength = Shader.PropertyToID("_GrainStrength");
        static readonly int FineSize = Shader.PropertyToID("_FineSize");
        static readonly int FineStrength = Shader.PropertyToID("_FineStrength");
        static readonly int Oil = Shader.PropertyToID("_Oil");
        static readonly int Translucency = Shader.PropertyToID("_Translucency");
        static readonly int Creases = Shader.PropertyToID("_Creases");
        static readonly int EdgeLight = Shader.PropertyToID("_EdgeLight");
        static readonly int EdgeRough = Shader.PropertyToID("_EdgeRough");
        static readonly int ColorCount = Shader.PropertyToID("_ColorCount");
        static readonly int PoreMap = Shader.PropertyToID("_PoreMap");
        static readonly int ColorRamp = Shader.PropertyToID("_ColorRamp");
        static readonly int ImageCount = Shader.PropertyToID("_ImageCount");
        static readonly int Images = Shader.PropertyToID("_Images");
        static readonly int[] ImagePlace =
        {
            Shader.PropertyToID("_ImagePlace0"),
            Shader.PropertyToID("_ImagePlace1"),
            Shader.PropertyToID("_ImagePlace2"),
            Shader.PropertyToID("_ImagePlace3"),
            Shader.PropertyToID("_ImagePlace4"),
            Shader.PropertyToID("_ImagePlace5"),
            Shader.PropertyToID("_ImagePlace6"),
            Shader.PropertyToID("_ImagePlace7")
        };
        static readonly int[] ImageExtra =
        {
            Shader.PropertyToID("_ImageExtra0"),
            Shader.PropertyToID("_ImageExtra1"),
            Shader.PropertyToID("_ImageExtra2"),
            Shader.PropertyToID("_ImageExtra3"),
            Shader.PropertyToID("_ImageExtra4"),
            Shader.PropertyToID("_ImageExtra5"),
            Shader.PropertyToID("_ImageExtra6"),
            Shader.PropertyToID("_ImageExtra7")
        };
        const string MeshUv = "_MESH_UV";

        public static bool Apply(Material material, FinishSettings settings, Texture pore, Texture ramp, Texture images, bool hasUvs)
        {
            if (material == null || settings == null)
                return false;

            Shader shader = Shader.Find(ShaderName);
            if (shader == null)
            {
                Debug.LogError("PaintMyMesh could not find shader " + ShaderName + ".");
                return false;
            }

            if (material.shader != shader)
                material.shader = shader;

            material.SetFloat(Roughness, settings.roughness);
            material.SetFloat(Metallic, settings.metallic);
            material.SetFloat(VariationSize, Mathf.Max(1f, settings.variationSize));
            material.SetFloat(GrainSize, Mathf.Max(1f, settings.grainSize));
            material.SetFloat(GrainStrength, settings.grainStrength);
            material.SetFloat(FineSize, Mathf.Max(1f, settings.fineSize));
            material.SetFloat(FineStrength, settings.fineStrength);
            material.SetFloat(Oil, settings.oil);
            material.SetFloat(Translucency, settings.translucency);
            material.SetFloat(Creases, settings.creases);
            material.SetFloat(EdgeLight, settings.edgeLight);
            material.SetFloat(EdgeRough, settings.edgeRough);
            int count = settings.colors != null ? settings.colors.Count : 0;
            material.SetFloat(ColorCount, Mathf.Clamp(count, 1, 32));
            if (pore != null)
                material.SetTexture(PoreMap, pore);
            if (ramp != null)
                material.SetTexture(ColorRamp, ramp);

            int imageCount = settings.images != null ? Mathf.Min(settings.images.Count, FinishImage.Max) : 0;
            var place = new Vector4[FinishImage.Max];
            var extra = new Vector4[FinishImage.Max];
            ImagePack(settings.images, place, extra);
            material.SetFloat(ImageCount, imageCount);
            for (int i = 0; i < FinishImage.Max; i++)
            {
                material.SetVector(ImagePlace[i], place[i]);
                material.SetVector(ImageExtra[i], extra[i]);
            }
            if (images != null)
                material.SetTexture(Images, images);
            if (hasUvs)
                material.EnableKeyword(MeshUv);
            else
                material.DisableKeyword(MeshUv);
            return true;
        }

        static void ImagePack(System.Collections.Generic.List<FinishImage> images, Vector4[] place, Vector4[] extra)
        {
            int count = images != null ? Mathf.Min(images.Count, FinishImage.Max) : 0;
            for (int i = 0; i < FinishImage.Max; i++)
            {
                if (i >= count || images[i].image == null)
                {
                    place[i] = new Vector4(0.5f, 0.5f, 0.2f, 0f);
                    extra[i] = Vector4.zero;
                    continue;
                }

                FinishImage image = images[i];
                place[i] = new Vector4(image.place.x, image.place.y, Mathf.Max(0.001f, image.size), image.rotation * Mathf.Deg2Rad);
                extra[i] = new Vector4(image.opacity, image.plane, 0f, 0f);
            }
        }
    }
}
