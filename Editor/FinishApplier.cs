using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PaintMyMesh
{
    /// <summary>Creates the material assets for a painted mesh and assigns them to its slots.</summary>
    public static class FinishApplier
    {
        public static bool Apply(PaintedMesh paint)
        {
            if (paint == null)
                return false;

            Renderer renderer = paint.Resolve();
            if (renderer == null)
                return false;

            if (paint.source != renderer)
            {
                Undo.RecordObject(paint, "Paint mesh");
                paint.source = renderer;
            }

            paint.MatchSlots();

            Material[] materials = renderer.sharedMaterials;
            int count = Mathf.Min(materials.Length, paint.slots.Count);
            Texture2D pore = LoadPore();
            bool changed = false;

            for (int i = 0; i < count; i++)
            {
                SlotFinish slot = paint.slots[i];
                if (slot == null)
                    continue;

                slot.Prepare();
                FinishSettings settings = slot.settings;
                if (settings == null)
                    continue;

                Material material = GetOrCreate(renderer, slot);
                if (material == null)
                    continue;

                string folder = MaterialFolder(renderer, slot);
                string rampPath = folder + "/" + Safe(RampName(slot)) + "_colors.asset";
                Texture2D ramp = ColorRamp.Build(rampPath, settings.colors);
                Texture2DArray images = ImageSet.Build(folder + "/" + Safe(RampName(slot)) + "_images.asset", settings.images);

                Undo.RecordObject(material, "Paint mesh");
                if (!FinishMaterials.Apply(material, settings, pore, ramp, images, MeshSurface.HasUvs(renderer)))
                    continue;

                material.name = string.IsNullOrEmpty(slot.slotName) ? material.name : slot.slotName;
                EditorUtility.SetDirty(material);
                materials[i] = material;
                changed = true;
            }

            if (!changed)
                return false;

            paint.applied = materials;
            AssignMaterials(renderer, materials);
            EditorUtility.SetDirty(paint);
            if (PrefabUtility.IsPartOfPrefabInstance(paint))
                PrefabUtility.RecordPrefabInstancePropertyModifications(paint);
            if (!_writingScene && paint.gameObject.scene.IsValid())
                EditorSceneManager.MarkSceneDirty(paint.gameObject.scene);
            return true;
        }

        static void AssignMaterials(Renderer renderer, Material[] materials)
        {
            SerializedObject serialized = new SerializedObject(renderer);
            SerializedProperty property = serialized.FindProperty("m_Materials");
            property.arraySize = materials.Length;
            for (int i = 0; i < materials.Length; i++)
                property.GetArrayElementAtIndex(i).objectReferenceValue = materials[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(renderer);
            if (PrefabUtility.IsPartOfPrefabInstance(renderer))
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
        }

        static bool _writingScene;

        [InitializeOnLoadMethod]
        static void KeepPaintOnSave()
        {
            EditorSceneManager.sceneSaving -= WritePaintIntoScene;
            EditorSceneManager.sceneSaving += WritePaintIntoScene;
            EditorSceneManager.sceneSaved -= RestoreAfterSave;
            EditorSceneManager.sceneSaved += RestoreAfterSave;
        }

        static void WritePaintIntoScene(UnityEngine.SceneManagement.Scene scene, string path)
        {
            _writingScene = true;
            try
            {
                RestoreScene(scene, true);
            }
            finally
            {
                _writingScene = false;
            }
        }

        static void RestoreAfterSave(UnityEngine.SceneManagement.Scene scene)
        {
            EditorApplication.delayCall += () => RestoreScene(scene, false);
        }

        static void RestoreScene(UnityEngine.SceneManagement.Scene scene, bool rebuild)
        {
            PaintedMesh[] painted = Object.FindObjectsByType<PaintedMesh>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < painted.Length; i++)
            {
                PaintedMesh paint = painted[i];
                if (paint == null || paint.gameObject.scene != scene)
                    continue;

                if (rebuild || paint.applied == null || paint.applied.Length == 0)
                {
                    Apply(paint);
                    continue;
                }

                Renderer renderer = paint.Resolve();
                if (renderer == null)
                    continue;

                Material[] current = renderer.sharedMaterials;
                bool same = current.Length == paint.applied.Length;
                for (int m = 0; same && m < current.Length; m++)
                    same = current[m] == paint.applied[m];
                if (!same)
                    AssignMaterials(renderer, paint.applied);
            }
        }

        public static SharedFinish SaveShared(PaintedMesh paint, SlotFinish slot, string finishName)
        {
            EnsureFolder("Assets/PaintMyMesh/Shared");
            string file = Safe(string.IsNullOrWhiteSpace(finishName) ? slot.slotName : finishName);
            string path = AssetDatabase.GenerateUniqueAssetPath("Assets/PaintMyMesh/Shared/" + file + ".asset");
            SharedFinish shared = ScriptableObject.CreateInstance<SharedFinish>();
            shared.CopyFrom(slot);
            AssetDatabase.CreateAsset(shared, path);
            slot.shared = shared;
            EditorUtility.SetDirty(paint);
            Apply(paint);
            return shared;
        }

        public static void Rename(SharedFinish shared, string finishName)
        {
            string safe = Safe(finishName);
            string path = AssetDatabase.GetAssetPath(shared);
            if (shared == null || string.IsNullOrEmpty(path) || string.IsNullOrEmpty(safe))
                return;

            string directory = Path.GetDirectoryName(path).Replace('\\', '/');
            string previous = Path.GetFileNameWithoutExtension(path);
            if (previous == safe)
                return;

            string error = AssetDatabase.RenameAsset(path, safe);
            if (!string.IsNullOrEmpty(error))
            {
                Debug.LogError(error);
                return;
            }

            RenameIfFound(directory + "/" + previous + ".mat", safe);
            RenameIfFound(directory + "/" + previous + "_colors.asset", safe + "_colors");
            RenameIfFound(directory + "/" + previous + "_images.asset", safe + "_images");
        }

        public static void SaveEdits(PaintedMesh paint, SlotFinish slot, string savedName)
        {
            if (slot == null)
                return;

            slot.Prepare();
            if (slot.shared == null)
            {
                SaveShared(paint, slot, savedName);
                AssetDatabase.SaveAssets();
                return;
            }

            Rename(slot.shared, savedName);
            EditorUtility.SetDirty(slot.shared);
            EditorUtility.SetDirty(paint);
            AssetDatabase.SaveAssets();
            Apply(paint);
        }

        public static SavedMesh SaveMesh(PaintedMesh paint, string meshName)
        {
            if (paint == null)
                return null;

            EnsureFolder("Assets/PaintMyMesh/Saved");
            string file = Safe(string.IsNullOrWhiteSpace(meshName) ? paint.name : meshName);
            string path = "Assets/PaintMyMesh/Saved/" + file + ".asset";
            SavedMesh saved = AssetDatabase.LoadAssetAtPath<SavedMesh>(path);
            if (saved == null)
            {
                saved = ScriptableObject.CreateInstance<SavedMesh>();
                AssetDatabase.CreateAsset(saved, path);
            }

            if (saved.slots == null)
                saved.slots = new System.Collections.Generic.List<SavedSlot>();
            else
                saved.slots.Clear();

            paint.MatchSlots();
            for (int i = 0; i < paint.slots.Count; i++)
            {
                SlotFinish slot = paint.slots[i];
                if (slot == null)
                    continue;

                slot.Prepare();
                saved.slots.Add(new SavedSlot
                {
                    slotName = slot.slotName,
                    settings = slot.settings != null ? slot.settings.Clone() : FinishSettings.Create(slot.slotName)
                });
            }

            EditorUtility.SetDirty(saved);
            EditorUtility.SetDirty(paint);
            AssetDatabase.SaveAssets();
            Apply(paint);
            return saved;
        }

        public static void LoadMesh(PaintedMesh paint, SavedMesh saved)
        {
            if (paint == null || saved == null || saved.slots == null)
                return;

            Undo.RecordObject(paint, "Load mesh");
            paint.MatchSlots();
            for (int i = 0; i < paint.slots.Count; i++)
            {
                SlotFinish slot = paint.slots[i];
                if (slot == null)
                    continue;

                for (int s = 0; s < saved.slots.Count; s++)
                {
                    SavedSlot stored = saved.slots[s];
                    if (stored == null || stored.settings == null || stored.slotName != slot.slotName)
                        continue;

                    slot.settings = stored.settings.Clone();
                    slot.shared = null;
                    break;
                }
            }

            EditorUtility.SetDirty(paint);
            Apply(paint);
        }

        public static void Clear(PaintedMesh paint)
        {
            if (paint == null)
                return;

            Undo.RecordObject(paint, "Clear mesh");
            paint.MatchSlots();
            for (int i = 0; i < paint.slots.Count; i++)
            {
                SlotFinish slot = paint.slots[i];
                if (slot == null)
                    continue;

                slot.shared = null;
                if (slot.settings == null)
                    slot.settings = FinishSettings.Blank();
                else
                    FinishSettings.Reset(slot.settings);
            }

            EditorUtility.SetDirty(paint);
            Apply(paint);
        }

        static void RenameIfFound(string path, string newName)
        {
            if (AssetDatabase.LoadAssetAtPath<Object>(path) == null)
                return;

            string error = AssetDatabase.RenameAsset(path, newName);
            if (!string.IsNullOrEmpty(error))
                Debug.LogError(error);
        }

        static string MaterialFolder(Renderer renderer, SlotFinish slot)
        {
            if (slot.shared != null)
            {
                EnsureFolder("Assets/PaintMyMesh/Shared");
                return "Assets/PaintMyMesh/Shared";
            }

            string folder = "Assets/PaintMyMesh/" + Safe(renderer.gameObject.name);
            EnsureFolder(folder);
            return folder;
        }

        static string RampName(SlotFinish slot)
        {
            if (slot.shared != null)
                return slot.shared.name;
            return string.IsNullOrEmpty(slot.slotName) ? "Slot" : slot.slotName;
        }

        static Material GetOrCreate(Renderer renderer, SlotFinish slot)
        {
            string path = MaterialFolder(renderer, slot) + "/" + Safe(slot.shared != null ? slot.shared.name : slot.slotName) + ".mat";

            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
                return material;

            Shader shader = Shader.Find(FinishMaterials.ShaderName);
            if (shader == null)
            {
                Debug.LogError("PaintMyMesh could not find shader " + FinishMaterials.ShaderName + ".");
                return null;
            }

            material = new Material(shader);
            material.name = Safe(slot.slotName);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        static Texture2D LoadPore()
        {
            TextureImporter importer = AssetImporter.GetAtPath(FinishMaterials.PorePath) as TextureImporter;
            if (importer != null && (importer.sRGBTexture || importer.wrapMode != TextureWrapMode.Repeat || importer.filterMode != FilterMode.Trilinear))
            {
                importer.sRGBTexture = false;
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.filterMode = FilterMode.Trilinear;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = true;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(FinishMaterials.PorePath);
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;

            string parent = Path.GetDirectoryName(path);
            if (string.IsNullOrEmpty(parent))
                return;

            parent = parent.Replace('\\', '/');
            if (!AssetDatabase.IsValidFolder(parent))
                EnsureFolder(parent);

            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        static string Safe(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Slot";

            char[] invalid = Path.GetInvalidFileNameChars();
            for (int i = 0; i < invalid.Length; i++)
                name = name.Replace(invalid[i], '_');

            name = name.Trim();
            return name.Length == 0 ? "Slot" : name;
        }
    }
}
