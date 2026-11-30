using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace PaintMyMesh
{
    /// <summary>Reads the imported mesh the finish is painted onto.</summary>
    public static class MeshSurface
    {
        public static Mesh SharedMesh(Renderer renderer)
        {
            if (renderer is SkinnedMeshRenderer skinned)
                return skinned.sharedMesh;

            MeshFilter filter = renderer != null ? renderer.GetComponent<MeshFilter>() : null;
            return filter != null ? filter.sharedMesh : null;
        }

        public static bool HasUvs(Renderer renderer)
        {
            Mesh mesh = SharedMesh(renderer);
            return mesh != null && mesh.HasVertexAttribute(VertexAttribute.TexCoord0);
        }

        public static Bounds Bounds(Renderer renderer)
        {
            Mesh mesh = SharedMesh(renderer);
            return mesh != null ? mesh.bounds : new Bounds(Vector3.zero, Vector3.one);
        }
    }
}
