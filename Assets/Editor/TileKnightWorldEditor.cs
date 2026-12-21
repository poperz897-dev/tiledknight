using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[CustomEditor(typeof(TileKnightWorld))]
public sealed class TileKnightWorldEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space(8f);
        TileKnightWorld world = (TileKnightWorld)target;

        if (GUILayout.Button("Rebuild Floor", GUILayout.Height(30f)))
        {
            Undo.RegisterFullObjectHierarchyUndo(world.gameObject, "Rebuild TiledKnight Floor");
            world.RebuildWorld();
            EditorUtility.SetDirty(world);
            EditorSceneManager.MarkSceneDirty(world.gameObject.scene);
        }

        EditorGUILayout.HelpBox(
            "Change the grid or paint settings above, then press Rebuild Floor. " +
            "The floor is a native mesh saved in Assets/Generated; no in-game menus or UI are used.",
            MessageType.Info);
    }
}
