using UnityEditor;
using UnityEngine;

namespace PaintMyMesh
{
    [CustomEditor(typeof(PaintedMesh))]
    public class PaintedMeshEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            EditorGUILayout.HelpBox("Choose a finish per slot from the PaintMyMesh menu.", MessageType.Info);
            if (GUILayout.Button("Open PaintMyMesh"))
                PaintWindow.Open();
        }
    }
}
