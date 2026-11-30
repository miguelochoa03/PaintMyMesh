using System.Collections.Generic;
using UnityEngine;

namespace PaintMyMesh
{
    /// <summary>Finds the mesh renderers on a selected model.</summary>
    public static class MeshPick
    {
        public static Renderer[] ModelRenderers(GameObject selected)
        {
            var found = new List<Renderer>();
            if (selected == null)
                return found.ToArray();

            Renderer[] renderers = selected.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer is MeshRenderer || renderer is SkinnedMeshRenderer)
                    found.Add(renderer);
            }

            return found.ToArray();
        }
    }
}
