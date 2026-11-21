using UnityEngine;
using UnityEditor;
using UnityEditorInternal;
using System.IO;
using System.Text;
using System.Collections.Generic;

public class ClaudeProjectDumper : EditorWindow
{
    private List<GameObject> targetsToExport = new List<GameObject>();
    private Vector2 scrollPos;
    private static HashSet<Object> referencedAssets = new HashSet<Object>();

    [MenuItem("Tools/Claude QA Exporter")]
    public static void ShowWindow()
    {
        GetWindow<ClaudeProjectDumper>("Claude QA Exporter");
    }

    private void OnGUI()
    {
        GUILayout.Label("1. Add Scene Objects & Collider Prefabs", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Select objects in your Hierarchy OR Prefabs in your Project window, then click 'Add Current Selection'. You can also drag & drop Prefabs directly below.", MessageType.Info);

        if (GUILayout.Button("Add Current Selection to List", GUILayout.Height(30)))
        {
            foreach (GameObject go in Selection.gameObjects)
            {
                if (!targetsToExport.Contains(go))
                    targetsToExport.Add(go);
            }
        }

        // Drag and Drop Box
        Rect dropArea = GUILayoutUtility.GetRect(0.0f, 40.0f, GUILayout.ExpandWidth(true));
        GUI.Box(dropArea, "Drag & Drop GameObjects or Collider Prefabs Here");
        HandleDragAndDrop(dropArea);

        GUILayout.Space(10);
        GUILayout.Label($"Queued Objects ({targetsToExport.Count}):", EditorStyles.boldLabel);

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.Height(180));
        for (int i = 0; i < targetsToExport.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            targetsToExport[i] = (GameObject)EditorGUILayout.ObjectField(targetsToExport[i], typeof(GameObject), true);
            if (GUILayout.Button("X", GUILayout.Width(25)))
            {
                targetsToExport.RemoveAt(i);
                i--;
            }
            EditorGUILayout.EndHorizontal();
        }
        EditorGUILayout.EndScrollView();

        if (GUILayout.Button("Clear List"))
        {
            targetsToExport.Clear();
        }

        GUILayout.Space(15);
        GUI.backgroundColor = Color.green;
        if (GUILayout.Button("Export Everything & Copy to Clipboard", GUILayout.Height(40)))
        {
            ExportContext(targetsToExport);
        }
        GUI.backgroundColor = Color.white;
    }

    private void HandleDragAndDrop(Rect dropArea)
    {
        Event evt = Event.current;
        if (evt.type == EventType.DragUpdated || evt.type == EventType.DragPerform)
        {
            if (!dropArea.Contains(evt.mousePosition)) return;

            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
            if (evt.type == EventType.DragPerform)
            {
                DragAndDrop.AcceptDrag();
                foreach (Object draggedObj in DragAndDrop.objectReferences)
                {
                    if (draggedObj is GameObject go && !targetsToExport.Contains(go))
                        targetsToExport.Add(go);
                }
            }
            evt.Use();
        }
    }

    public static void ExportContext(List<GameObject> objectsToDump)
    {
        referencedAssets.Clear();
        StringBuilder sb = new StringBuilder();

        // 1. Packages/manifest.json
        sb.AppendLine("=== PACKAGES / MANIFEST.JSON ===");
        string manifestPath = Path.Combine(Application.dataPath, "../Packages/manifest.json");
        if (File.Exists(manifestPath))
            sb.AppendLine(File.ReadAllText(manifestPath));

        // 2. Build Settings Scenes
        sb.AppendLine("\n=== BUILD SETTINGS SCENES ===");
        foreach (var scene in EditorBuildSettings.scenes)
            sb.AppendLine($"[{(scene.enabled ? "Enabled" : "Disabled")}] {scene.path}");

        // 3. Tags & Layers
        sb.AppendLine("\n=== TAGS ===");
        sb.AppendLine(string.Join(", ", InternalEditorUtility.tags));
        sb.AppendLine("\n=== LAYERS ===");
        for (int i = 0; i < 32; i++)
        {
            string layerName = LayerMask.LayerToName(i);
            if (!string.IsNullOrEmpty(layerName))
                sb.AppendLine($"Layer {i}: {layerName}");
        }

        // 4. Queued Objects & Prefabs
        sb.AppendLine("\n=== INSPECTOR VALUES (SCENE OBJECTS & SELECTED PREFABS) ===");
        foreach (GameObject obj in objectsToDump)
        {
            if (obj == null) continue;
            string sourceType = PrefabUtility.IsPartOfPrefabAsset(obj) ? "Prefab Asset" : "Scene Object";
            sb.AppendLine($"\n--- [{sourceType}] {obj.name} ---");
            DumpGameObject(obj, sb, 0, true);
        }

        // 5. Any Extra Referenced Prefabs & ScriptableObjects
        if (referencedAssets.Count > 0)
        {
            sb.AppendLine("\n=== AUTO-DISCOVERED REFERENCED PREFABS & ASSETS ===");
            foreach (Object asset in referencedAssets)
            {
                if (asset is GameObject prefab && !objectsToDump.Contains(prefab))
                {
                    sb.AppendLine($"\n[Referenced Prefab: {prefab.name}]");
                    DumpGameObject(prefab, sb, 1, false);
                }
                else if (asset is ScriptableObject soAsset)
                {
                    sb.AppendLine($"\n[Referenced ScriptableObject: {soAsset.name} ({soAsset.GetType().Name})]");
                    DumpSerializedProperties(soAsset, sb, "  ", false);
                }
            }
        }

        string outPath = Path.Combine(Application.dataPath, "../Claude_QA_Context.txt");
        File.WriteAllText(outPath, sb.ToString());
        GUIUtility.systemCopyBuffer = sb.ToString();

        Debug.Log($"[Claude Exporter] Exported {objectsToDump.Count} objects! Copied to clipboard AND saved to: {Path.GetFullPath(outPath)}");
    }

    private static void DumpGameObject(GameObject obj, StringBuilder sb, int indent, bool collectRefs)
    {
        string pad = new string(' ', indent * 2);
        sb.AppendLine($"{pad}GameObject: {obj.name} (Tag: {obj.tag}, Layer: {LayerMask.LayerToName(obj.layer)})");

        foreach (Component comp in obj.GetComponents<Component>())
        {
            if (comp == null || comp is Transform) continue;
            sb.AppendLine($"{pad}  Component: {comp.GetType().Name}");
            DumpSerializedProperties(comp, sb, pad + "    ", collectRefs);
        }

        foreach (Transform child in obj.transform)
            DumpGameObject(child.gameObject, sb, indent + 1, collectRefs);
    }

    private static void DumpSerializedProperties(Object target, StringBuilder sb, string pad, bool collectRefs)
    {
        SerializedObject so = new SerializedObject(target);
        SerializedProperty prop = so.GetIterator();
        while (prop.NextVisible(true))
        {
            if (prop.name == "m_Script") continue;
            sb.AppendLine($"{pad}{prop.name}: {GetPropValue(prop, collectRefs)}");
        }
    }

    private static string GetPropValue(SerializedProperty prop, bool collectRefs)
    {
        if (prop.propertyType == SerializedPropertyType.ObjectReference)
        {
            Object refObj = prop.objectReferenceValue;
            if (refObj == null) return "None";

            if (refObj is Component refComp && PrefabUtility.IsPartOfPrefabAsset(refComp.gameObject))
            {
                if (collectRefs) referencedAssets.Add(refComp.gameObject.transform.root.gameObject);
                return $"{refComp.gameObject.name} ({refComp.GetType().Name})";
            }
            if (refObj is GameObject refGo && PrefabUtility.IsPartOfPrefabAsset(refGo))
            {
                if (collectRefs) referencedAssets.Add(refGo.transform.root.gameObject);
                return $"{refGo.name} (Prefab)";
            }
            if (refObj is ScriptableObject)
            {
                if (collectRefs) referencedAssets.Add(refObj);
                return $"{refObj.name} (ScriptableObject)";
            }

            return refObj.name;
        }

        return prop.propertyType switch
        {
            SerializedPropertyType.Integer => prop.intValue.ToString(),
            SerializedPropertyType.Boolean => prop.boolValue.ToString(),
            SerializedPropertyType.Float => prop.floatValue.ToString("0.###"),
            SerializedPropertyType.String => $"\"{prop.stringValue}\"",
            SerializedPropertyType.Enum => prop.enumDisplayNames.Length > prop.enumValueIndex && prop.enumValueIndex >= 0
                ? prop.enumDisplayNames[prop.enumValueIndex] : prop.enumValueIndex.ToString(),
            SerializedPropertyType.Vector2 => prop.vector2Value.ToString(),
            SerializedPropertyType.Vector3 => prop.vector3Value.ToString(),
            SerializedPropertyType.LayerMask => LayerMask.LayerToName(prop.intValue) != "" ? LayerMask.LayerToName(prop.intValue) : prop.intValue.ToString(),
            _ => $"({prop.propertyType})"
        };
    }
}
