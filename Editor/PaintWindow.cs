using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace PaintMyMesh
{
    /// <summary>Lists the material slots on the selected model and paints a finish onto each one.</summary>
    public class PaintWindow : EditorWindow
    {
        static readonly GUIContent Amount = new GUIContent("Amount", "How much this color pulls the mix.");
        static readonly GUIContent VariationSize = new GUIContent("Variation size", "How large the soft shifts between colors are.");
        static readonly GUIContent Roughness = new GUIContent("Roughness");
        static readonly GUIContent Metal = new GUIContent("Metal");
        static readonly GUIContent GrainSize = new GUIContent("Grain size");
        static readonly GUIContent Grain = new GUIContent("Grain");
        static readonly GUIContent FineSize = new GUIContent("Fine grain size");
        static readonly GUIContent Fine = new GUIContent("Fine grain");
        static readonly GUIContent Oil = new GUIContent("Oil");
        static readonly GUIContent Translucency = new GUIContent("Translucency");
        static readonly GUIContent Creases = new GUIContent("Creases");
        static readonly GUIContent EdgeLight = new GUIContent("Edge light");
        static readonly GUIContent EdgeRough = new GUIContent("Edge rough");
        static readonly GUIContent SavedMeshField = new GUIContent("Saved mesh", "A whole mesh you already saved.");

        static GUIStyle _heading;

        Vector2 _scroll;
        ulong _selectionId;
        int _rendererIndex;
        ulong _draftRenderer;
        List<SlotFinish> _draft = new List<SlotFinish>();
        SavedMesh _savedMesh;
        string _meshName = "";

        [MenuItem("PaintMyMesh/Paint")]
        public static void Open()
        {
            GetWindow<PaintWindow>("PaintMyMesh");
        }

        void OnEnable()
        {
            minSize = new Vector2(280f, 220f);
            Selection.selectionChanged += Repaint;
        }

        void OnDisable()
        {
            Selection.selectionChanged -= Repaint;
        }

        void OnGUI()
        {
            float previousLabel = EditorGUIUtility.labelWidth;
            float usable = Mathf.Max(120f, position.width - 36f);
            EditorGUIUtility.labelWidth = Mathf.Clamp(usable * 0.42f, 64f, Mathf.Min(150f, usable - 80f));
            try
            {
                DrawWindow();
            }
            finally
            {
                EditorGUIUtility.labelWidth = previousLabel;
            }
        }

        void DrawWindow()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            GameObject selected = Selection.activeGameObject;
            if (selected == null)
            {
                EditorGUILayout.HelpBox("Select an imported model. Each material name becomes a slot.", MessageType.Info);
                EditorGUILayout.EndScrollView();
                return;
            }

            ulong selectionId = EntityId.ToULong(selected.GetEntityId());
            if (selectionId != _selectionId)
            {
                _selectionId = selectionId;
                _rendererIndex = 0;
                _meshName = "";
                _savedMesh = null;
            }

            Renderer[] renderers = MeshPick.ModelRenderers(selected);
            if (renderers.Length == 0)
            {
                EditorGUILayout.HelpBox("Select an imported model. Each material name becomes a slot.", MessageType.Info);
                EditorGUILayout.EndScrollView();
                return;
            }

            if (_rendererIndex >= renderers.Length)
                _rendererIndex = 0;

            if (renderers.Length > 1)
            {
                string[] names = new string[renderers.Length];
                for (int i = 0; i < renderers.Length; i++)
                    names[i] = renderers[i].name;
                _rendererIndex = EditorGUILayout.Popup("Mesh", _rendererIndex, names);
            }

            Renderer renderer = renderers[_rendererIndex];
            if (!renderer.gameObject.scene.IsValid())
            {
                EditorGUILayout.HelpBox("Drag the model into the scene, then select that copy. The finish is stored on the object in the scene.", MessageType.Info);
                EditorGUILayout.EndScrollView();
                return;
            }

            Wrapped(renderer.name, HeadingStyle());
            Wrapped("Every slot has the same controls. Added colors mix together. Amount is how much each color pulls that mix.", EditorStyles.wordWrappedLabel);

            if (renderer.sharedMaterials == null || renderer.sharedMaterials.Length == 0)
            {
                EditorGUILayout.HelpBox("This mesh has no material slots. Assign names in Blender, then import it again.", MessageType.Warning);
                EditorGUILayout.EndScrollView();
                return;
            }

            PaintedMesh paint = renderer.GetComponent<PaintedMesh>();
            if (paint != null)
                DrawLive(paint, renderer);
            else
                DrawDraft(renderer);

            EditorGUILayout.EndScrollView();
        }

        void DrawLive(PaintedMesh paint, Renderer renderer)
        {
            paint.MatchSlots();
            for (int i = 0; i < paint.slots.Count; i++)
            {
                SlotFinish existing = paint.slots[i];
                if (existing != null && existing.shared != null && existing.shared.settings != null)
                {
                    existing.settings = existing.shared.settings.Clone();
                    existing.shared = null;
                    EditorUtility.SetDirty(paint);
                }
            }

            SerializedObject serialized = new SerializedObject(paint);
            serialized.Update();
            SerializedProperty slots = serialized.FindProperty("slots");
            bool changed = false;

            for (int i = 0; i < slots.arraySize; i++)
            {
                SerializedProperty slot = slots.GetArrayElementAtIndex(i);
                string slotName = slot.FindPropertyRelative("slotName").stringValue;
                EditorGUILayout.Space();
                SlotHeading(string.IsNullOrEmpty(slotName) ? "Slot " + (i + 1) : slotName);
                changed |= DrawSettings(slot.FindPropertyRelative("settings"));
                changed |= DrawImages(slot.FindPropertyRelative("settings").FindPropertyRelative("images"), renderer);
            }

            if (serialized.ApplyModifiedProperties())
                changed = true;

            bool editing = Event.current == null || Event.current.type != EventType.Layout;
            if (editing && changed)
                FinishApplier.Apply(paint);

            DrawMeshFooter(paint, renderer, serialized);
        }

        void DrawDraft(Renderer renderer)
        {
            EnsureDraft(renderer);

            for (int i = 0; i < _draft.Count; i++)
            {
                SlotFinish slot = _draft[i];
                EditorGUILayout.Space();
                SlotHeading(string.IsNullOrEmpty(slot.slotName) ? "Slot " + (i + 1) : slot.slotName);
                DrawPlain(slot.settings);
                DrawPlainImages(slot.settings, renderer);
            }

            EditorGUILayout.Space();
            DrawMeshFooter(null, renderer, null);
        }

        void EnsureDraft(Renderer renderer)
        {
            Material[] materials = renderer.sharedMaterials;
            ulong rendererId = EntityId.ToULong(renderer.GetEntityId());
            if (_draftRenderer == rendererId && _draft.Count == materials.Length)
                return;

            _draftRenderer = rendererId;
            _draft = new List<SlotFinish>();
            for (int i = 0; i < materials.Length; i++)
                _draft.Add(SlotFinish.Create(FinishNames.Read(materials[i], i)));
        }

        static bool DrawSettings(SerializedProperty settings)
        {
            if (settings == null)
                return false;

            EditorGUI.BeginChangeCheck();
            DrawColorList(settings.FindPropertyRelative("colors"));
            EditorGUILayout.PropertyField(settings.FindPropertyRelative("variationSize"), VariationSize);
            EditorGUILayout.PropertyField(settings.FindPropertyRelative("roughness"), Roughness);
            EditorGUILayout.PropertyField(settings.FindPropertyRelative("metallic"), Metal);
            EditorGUILayout.PropertyField(settings.FindPropertyRelative("grainSize"), GrainSize);
            EditorGUILayout.PropertyField(settings.FindPropertyRelative("grainStrength"), Grain);
            EditorGUILayout.PropertyField(settings.FindPropertyRelative("fineSize"), FineSize);
            EditorGUILayout.PropertyField(settings.FindPropertyRelative("fineStrength"), Fine);
            EditorGUILayout.PropertyField(settings.FindPropertyRelative("oil"), Oil);
            EditorGUILayout.PropertyField(settings.FindPropertyRelative("translucency"), Translucency);
            EditorGUILayout.PropertyField(settings.FindPropertyRelative("creases"), Creases);
            EditorGUILayout.PropertyField(settings.FindPropertyRelative("edgeLight"), EdgeLight);
            EditorGUILayout.PropertyField(settings.FindPropertyRelative("edgeRough"), EdgeRough);
            return EditorGUI.EndChangeCheck();
        }

        static void DrawColorList(SerializedProperty colors)
        {
            SectionHeading("Colors");
            if (colors == null)
                return;

            for (int i = 0; i < colors.arraySize; i++)
            {
                SerializedProperty item = colors.GetArrayElementAtIndex(i);
                EditorGUILayout.PropertyField(item.FindPropertyRelative("color"), new GUIContent("Color " + (i + 1)));
                EditorGUILayout.PropertyField(item.FindPropertyRelative("weight"), Amount);
                if (GUILayout.Button("Remove color " + (i + 1)))
                {
                    colors.DeleteArrayElementAtIndex(i);
                    break;
                }
            }

            if (GUILayout.Button("Add color"))
            {
                int index = colors.arraySize;
                colors.arraySize++;
                SerializedProperty added = colors.GetArrayElementAtIndex(index);
                Color seed = index > 0
                    ? colors.GetArrayElementAtIndex(index - 1).FindPropertyRelative("color").colorValue
                    : new Color(0.62f, 0.62f, 0.62f);
                added.FindPropertyRelative("color").colorValue = Shift(seed);
                added.FindPropertyRelative("weight").floatValue = 1f;
            }
        }

        static void DrawPlain(FinishSettings settings)
        {
            if (settings.colors == null)
                settings.colors = new List<FinishColor>();

            SectionHeading("Colors");
            for (int i = 0; i < settings.colors.Count; i++)
            {
                FinishColor entry = settings.colors[i];
                entry.color = EditorGUILayout.ColorField("Color " + (i + 1), entry.color);
                entry.weight = EditorGUILayout.Slider(Amount, entry.weight, 0f, 4f);
                settings.colors[i] = entry;
                if (GUILayout.Button("Remove color " + (i + 1)))
                {
                    settings.colors.RemoveAt(i);
                    break;
                }
            }

            if (GUILayout.Button("Add color"))
            {
                Color seed = settings.colors.Count > 0 ? settings.colors[settings.colors.Count - 1].color : new Color(0.62f, 0.62f, 0.62f);
                settings.colors.Add(FinishColor.Make(Shift(seed), 1f));
            }

            settings.variationSize = EditorGUILayout.Slider(VariationSize, settings.variationSize, 1f, 40f);
            settings.roughness = EditorGUILayout.Slider(Roughness, settings.roughness, 0f, 1f);
            settings.metallic = EditorGUILayout.Slider(Metal, settings.metallic, 0f, 1f);
            settings.grainSize = EditorGUILayout.Slider(GrainSize, settings.grainSize, 1f, 120f);
            settings.grainStrength = EditorGUILayout.Slider(Grain, settings.grainStrength, 0f, 1f);
            settings.fineSize = EditorGUILayout.Slider(FineSize, settings.fineSize, 1f, 160f);
            settings.fineStrength = EditorGUILayout.Slider(Fine, settings.fineStrength, 0f, 1f);
            settings.oil = EditorGUILayout.Slider(Oil, settings.oil, 0f, 1f);
            settings.translucency = EditorGUILayout.Slider(Translucency, settings.translucency, 0f, 1f);
            settings.creases = EditorGUILayout.Slider(Creases, settings.creases, 0f, 1f);
            settings.edgeLight = EditorGUILayout.Slider(EdgeLight, settings.edgeLight, 0f, 1f);
            settings.edgeRough = EditorGUILayout.Slider(EdgeRough, settings.edgeRough, 0f, 1f);
        }

        bool DrawImages(SerializedProperty images, Renderer renderer)
        {
            if (images == null)
                return false;

            EditorGUI.BeginChangeCheck();
            Wrapped("Add a picture, then move it with Horizontal, Vertical, Size, Turn, and Opacity. The same controls cover every slot.", EditorStyles.wordWrappedLabel);
            SectionHeading("Images");
            bool hasUvs = MeshSurface.HasUvs(renderer);
            Bounds bounds = MeshSurface.Bounds(renderer);

            for (int i = 0; i < images.arraySize && i < FinishImage.Max; i++)
            {
                SerializedProperty item = images.GetArrayElementAtIndex(i);
                EditorGUILayout.PropertyField(item.FindPropertyRelative("image"), new GUIContent("Image " + (i + 1)));
                SerializedProperty plane = item.FindPropertyRelative("plane");
                if (!hasUvs)
                    plane.intValue = EditorGUILayout.Popup("Side", plane.intValue, new[] { "Front", "Side", "Top" });

                SerializedProperty place = item.FindPropertyRelative("place");
                Vector2 value = place.vector2Value;
                value.x = WideSlider("Horizontal", value.x, -20f, 20f);
                value.y = WideSlider("Vertical", value.y, -20f, 20f);
                place.vector2Value = value;
                SerializedProperty size = item.FindPropertyRelative("size");
                size.floatValue = WideSlider("Size", size.floatValue, 0.001f, 30f);
                SerializedProperty rotation = item.FindPropertyRelative("rotation");
                rotation.floatValue = WideSlider("Turn", rotation.floatValue, -720f, 720f);
                SerializedProperty opacity = item.FindPropertyRelative("opacity");
                opacity.floatValue = EditorGUILayout.Slider("Opacity", opacity.floatValue, 0f, 1f);

                if (GUILayout.Button("Remove image " + (i + 1)))
                {
                    images.DeleteArrayElementAtIndex(i);
                    break;
                }
            }

            if (images.arraySize < FinishImage.Max && GUILayout.Button("Add image"))
            {
                int index = images.arraySize;
                images.arraySize = index + 1;
                SerializedProperty added = images.GetArrayElementAtIndex(index);
                FinishImage made = FinishImage.Make(hasUvs, bounds);
                made.place.x += 0.35f * index;
                added.FindPropertyRelative("image").objectReferenceValue = null;
                added.FindPropertyRelative("place").vector2Value = made.place;
                added.FindPropertyRelative("size").floatValue = made.size;
                added.FindPropertyRelative("opacity").floatValue = made.opacity;
                added.FindPropertyRelative("rotation").floatValue = 0f;
                added.FindPropertyRelative("plane").intValue = 0;
            }

            return EditorGUI.EndChangeCheck();
        }

        void DrawPlainImages(FinishSettings settings, Renderer renderer)
        {
            if (settings.images == null)
                settings.images = new List<FinishImage>();

            Wrapped("Add a picture, then move it with the sliders. It shows on the model after Paint mesh.", EditorStyles.wordWrappedLabel);
            SectionHeading("Images");
            bool hasUvs = MeshSurface.HasUvs(renderer);
            Bounds bounds = MeshSurface.Bounds(renderer);

            for (int i = 0; i < settings.images.Count && i < FinishImage.Max; i++)
            {
                FinishImage image = settings.images[i];
                image.image = (Texture2D)EditorGUILayout.ObjectField("Image " + (i + 1), image.image, typeof(Texture2D), false);
                if (!hasUvs)
                    image.plane = EditorGUILayout.Popup("Side", image.plane, new[] { "Front", "Side", "Top" });

                image.place.x = WideSlider("Horizontal", image.place.x, -20f, 20f);
                image.place.y = WideSlider("Vertical", image.place.y, -20f, 20f);
                image.size = WideSlider("Size", image.size, 0.001f, 30f);
                image.rotation = WideSlider("Turn", image.rotation, -720f, 720f);
                image.opacity = EditorGUILayout.Slider("Opacity", image.opacity, 0f, 1f);
                settings.images[i] = image;

                if (GUILayout.Button("Remove image " + (i + 1)))
                {
                    settings.images.RemoveAt(i);
                    break;
                }
            }

            if (settings.images.Count < FinishImage.Max && GUILayout.Button("Add image"))
            {
                FinishImage made = FinishImage.Make(hasUvs, bounds);
                made.place.x += 0.35f * settings.images.Count;
                settings.images.Add(made);
            }
        }

        static float WideSlider(string label, float value, float min, float max)
        {
            if (value < min)
                min = value;
            if (value > max)
                max = value;
            return EditorGUILayout.Slider(label, value, min, max);
        }

        void DrawMeshFooter(PaintedMesh paint, Renderer renderer, SerializedObject serialized)
        {
            EditorGUILayout.Space(14f);
            SectionHeading("Save mesh");
            Wrapped("Saves every slot on this mesh together. Colors, images, and all the sliders.", EditorStyles.wordWrappedLabel);

            if (string.IsNullOrEmpty(_meshName))
                _meshName = renderer.name;
            _meshName = EditorGUILayout.TextField("Name", _meshName);

            if (paint != null)
            {
                EditorGUI.BeginChangeCheck();
                SavedMesh picked = (SavedMesh)EditorGUILayout.ObjectField(SavedMeshField, _savedMesh, typeof(SavedMesh), false);
                if (EditorGUI.EndChangeCheck())
                {
                    _savedMesh = picked;
                    if (picked != null)
                    {
                        if (serialized != null)
                            serialized.ApplyModifiedProperties();
                        FinishApplier.LoadMesh(paint, picked);
                        _meshName = picked.name;
                    }
                }
            }

            if (GUILayout.Button("Save mesh"))
            {
                PaintedMesh target = EnsurePainted(paint, renderer);
                if (serialized != null)
                    serialized.ApplyModifiedProperties();
                _savedMesh = FinishApplier.SaveMesh(target, _meshName);
                if (_savedMesh != null)
                    _meshName = _savedMesh.name;
            }

            EditorGUILayout.Space();
            if (paint == null)
                Wrapped("Paint mesh writes this onto the model. Until then, the mesh keeps the materials it came in with, and these settings stay in this window.", EditorStyles.wordWrappedLabel);
            else
                Wrapped("Moving a control updates the mesh. Paint mesh applies every slot again.", EditorStyles.wordWrappedLabel);

            if (GUILayout.Button("Paint mesh"))
            {
                if (serialized != null)
                    serialized.ApplyModifiedProperties();
                EnsurePainted(paint, renderer);
                if (paint != null)
                    FinishApplier.Apply(paint);
            }

            EditorGUILayout.Space();
            Wrapped("Clear removes every color and image, and puts the sliders back to a blank start.", EditorStyles.wordWrappedLabel);
            if (GUILayout.Button("Clear"))
            {
                if (EditorUtility.DisplayDialog("Clear mesh", "Wipe every slot back to a blank start?", "Clear", "Cancel"))
                {
                    _savedMesh = null;
                    _meshName = renderer.name;
                    if (paint == null)
                    {
                        for (int i = 0; i < _draft.Count; i++)
                        {
                            SlotFinish slot = _draft[i];
                            if (slot == null)
                                continue;
                            FinishSettings.Reset(slot.settings);
                        }
                    }
                    else
                    {
                        ClearSlots(serialized);
                        serialized.ApplyModifiedProperties();
                        FinishApplier.Apply(paint);
                    }
                }
            }
        }

        static void ClearSlots(SerializedObject serialized)
        {
            SerializedProperty slots = serialized.FindProperty("slots");
            for (int i = 0; i < slots.arraySize; i++)
            {
                SerializedProperty slot = slots.GetArrayElementAtIndex(i);
                SerializedProperty shared = slot.FindPropertyRelative("shared");
                if (shared != null)
                    shared.objectReferenceValue = null;

                SerializedProperty settings = slot.FindPropertyRelative("settings");
                if (settings == null)
                    continue;

                SerializedProperty colors = settings.FindPropertyRelative("colors");
                if (colors != null)
                    colors.arraySize = 0;
                SerializedProperty images = settings.FindPropertyRelative("images");
                if (images != null)
                    images.arraySize = 0;

                Zero(settings, "metallic");
                Zero(settings, "grainStrength");
                Zero(settings, "fineStrength");
                Zero(settings, "oil");
                Zero(settings, "translucency");
                Zero(settings, "creases");
                Zero(settings, "edgeLight");
                Zero(settings, "edgeRough");
                SetFloat(settings, "roughness", 0.5f);
                SetFloat(settings, "variationSize", 6f);
                SetFloat(settings, "grainSize", 24f);
                SetFloat(settings, "fineSize", 80f);
            }
        }

        static void Zero(SerializedProperty settings, string field)
        {
            SetFloat(settings, field, 0f);
        }

        static void SetFloat(SerializedProperty settings, string field, float value)
        {
            SerializedProperty property = settings.FindPropertyRelative(field);
            if (property != null)
                property.floatValue = value;
        }

        PaintedMesh EnsurePainted(PaintedMesh paint, Renderer renderer)
        {
            if (paint != null)
                return paint;

            PaintedMesh created = Undo.AddComponent<PaintedMesh>(renderer.gameObject);
            Undo.RecordObject(created, "Paint mesh");
            created.source = renderer;
            created.slots = new List<SlotFinish>(_draft);
            _draft = new List<SlotFinish>();
            _draftRenderer = 0;
            FinishApplier.Apply(created);
            return created;
        }

        static GUIStyle _sectionHeading;

        static void SectionHeading(string name)
        {
            if (_sectionHeading == null)
            {
                _sectionHeading = new GUIStyle(EditorStyles.boldLabel)
                {
                    wordWrap = true,
                    fontSize = 12,
                    alignment = TextAnchor.MiddleLeft
                };
            }

            bool pro = EditorGUIUtility.isProSkin;
            _sectionHeading.normal.textColor = pro ? new Color(0.82f, 0.86f, 0.9f) : new Color(0.22f, 0.28f, 0.32f);
            float width = Mathf.Max(40f, EditorGUIUtility.currentViewWidth - 36f);
            float textHeight = _sectionHeading.CalcHeight(new GUIContent(name), width - 10f);
            Rect rect = GUILayoutUtility.GetRect(width, textHeight + 4f);
            EditorGUI.DrawRect(rect, pro ? new Color(0.16f, 0.16f, 0.16f) : new Color(0.86f, 0.88f, 0.9f));
            EditorGUI.DrawRect(new Rect(rect.x, rect.y, 3f, rect.height), new Color(0.55f, 0.62f, 0.68f));
            GUI.Label(new Rect(rect.x + 8f, rect.y + 2f, rect.width - 12f, textHeight), name, _sectionHeading);
        }

        static GUIStyle _slotHeading;

        static void SlotHeading(string name)
        {
            if (_slotHeading == null)
            {
                _slotHeading = new GUIStyle(EditorStyles.boldLabel)
                {
                    wordWrap = true,
                    fontSize = 15,
                    alignment = TextAnchor.MiddleLeft
                };
            }

            bool pro = EditorGUIUtility.isProSkin;
            _slotHeading.normal.textColor = pro ? new Color(0.96f, 0.93f, 0.86f) : new Color(0.16f, 0.14f, 0.1f);

            float width = Mathf.Max(40f, EditorGUIUtility.currentViewWidth - 28f);
            float textHeight = _slotHeading.CalcHeight(new GUIContent(name), width - 16f);
            Rect rect = GUILayoutUtility.GetRect(width, textHeight + 10f);
            EditorGUI.DrawRect(rect, pro ? new Color(0.2f, 0.27f, 0.33f) : new Color(0.73f, 0.81f, 0.86f));
            EditorGUI.DrawRect(new Rect(rect.x, rect.y, 4f, rect.height), new Color(0.93f, 0.58f, 0.22f));
            GUI.Label(new Rect(rect.x + 12f, rect.y + 5f, rect.width - 16f, textHeight), name, _slotHeading);
        }

        static GUIStyle HeadingStyle()
        {
            if (_heading == null)
                _heading = new GUIStyle(EditorStyles.boldLabel) { wordWrap = true };
            return _heading;
        }

        static void Wrapped(string text, GUIStyle style)
        {
            if (string.IsNullOrEmpty(text))
                return;

            float width = Mathf.Max(40f, EditorGUIUtility.currentViewWidth - 40f);
            float height = style.CalcHeight(new GUIContent(text), width);
            EditorGUILayout.LabelField(new GUIContent(text), style, GUILayout.Height(height));
        }

        static Color Shift(Color color)
        {
            Color.RGBToHSV(color, out float h, out float s, out float v);
            return Color.HSVToRGB(Mathf.Repeat(h + 0.08f, 1f), Mathf.Max(s, 0.2f), Mathf.Max(v, 0.35f));
        }
    }
}
