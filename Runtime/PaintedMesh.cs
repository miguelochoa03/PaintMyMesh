using System.Collections.Generic;
using UnityEngine;

namespace PaintMyMesh
{
    /// <summary>Holds the finish for each material slot on an imported mesh.</summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("PaintMyMesh/Painted Mesh")]
    public class PaintedMesh : MonoBehaviour
    {
        public Renderer source;
        public List<SlotFinish> slots = new List<SlotFinish>();
        [HideInInspector] public Material[] applied;

        public Renderer Resolve()
        {
            if (source != null)
                return source;

            SkinnedMeshRenderer skinned = GetComponent<SkinnedMeshRenderer>();
            if (skinned != null)
                return skinned;

            MeshRenderer mesh = GetComponent<MeshRenderer>();
            if (mesh != null)
                return mesh;

            skinned = GetComponentInChildren<SkinnedMeshRenderer>();
            if (skinned != null)
                return skinned;

            return GetComponentInChildren<MeshRenderer>();
        }

        public void MatchSlots()
        {
            Renderer renderer = Resolve();
            if (renderer == null)
                return;

            if (slots == null)
                slots = new List<SlotFinish>();

            Material[] materials = renderer.sharedMaterials;
            while (slots.Count < materials.Length)
            {
                Material material = materials[slots.Count];
                slots.Add(SlotFinish.Create(FinishNames.Read(material, slots.Count)));
            }

            if (slots.Count > materials.Length)
                slots.RemoveRange(materials.Length, slots.Count - materials.Length);

            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i] == null)
                    slots[i] = SlotFinish.Create(FinishNames.Read(i < materials.Length ? materials[i] : null, i));
                else
                    slots[i].Prepare();
            }
        }
    }
}
