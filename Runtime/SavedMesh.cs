using System;
using System.Collections.Generic;
using UnityEngine;

namespace PaintMyMesh
{
    /// <summary>One slot stored inside a saved mesh.</summary>
    [Serializable]
    public class SavedSlot
    {
        public string slotName;
        public FinishSettings settings;
    }

    /// <summary>Every slot on a mesh, saved together.</summary>
    [CreateAssetMenu(fileName = "Mesh", menuName = "PaintMyMesh/Saved Mesh")]
    public class SavedMesh : ScriptableObject
    {
        public List<SavedSlot> slots = new List<SavedSlot>();
    }
}
