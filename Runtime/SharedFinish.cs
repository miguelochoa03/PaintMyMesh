using UnityEngine;

namespace PaintMyMesh
{
    /// <summary>One finish reused by every mesh that points at it.</summary>
    [CreateAssetMenu(fileName = "Finish", menuName = "PaintMyMesh/Shared Finish")]
    public class SharedFinish : ScriptableObject
    {
        public FinishSettings settings = FinishSettings.Create("Finish");

        public void CopyFrom(SlotFinish slot)
        {
            settings = slot.settings != null ? slot.settings.Clone() : FinishSettings.Create(slot.slotName);
        }
    }
}
