using System;
using UnityEngine;

namespace PaintMyMesh
{
    /// <summary>One imported material slot and the finish covering it.</summary>
    [Serializable]
    public class SlotFinish
    {
        public string slotName;
        public SharedFinish shared;
        public FinishSettings settings;

        public FinishSettings ActiveSettings => shared != null && shared.settings != null ? shared.settings : settings;

        public static SlotFinish Create(string name)
        {
            return new SlotFinish
            {
                slotName = name,
                settings = FinishSettings.Create(name)
            };
        }

        public void Prepare()
        {
            if (settings == null || settings.colors == null)
                settings = FinishSettings.Create(slotName);

            if (shared != null && (shared.settings == null || shared.settings.colors == null))
                shared.settings = FinishSettings.Create(slotName);
        }
    }
}
