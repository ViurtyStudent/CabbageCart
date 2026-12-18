using System;
using System.IO;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

public class ItemImporter : EditorWindow
{
    private string folder;
    private string report;
    private Vector2 scroll;

    [MenuItem("Tools/Import cart items")]
    public static void Open() => GetWindow<ItemImporter>("Cart items");

    private void OnEnable() => folder = Path.GetFullPath("Items");

    private void OnGUI()
    {
        folder = EditorGUILayout.TextField("Папка JSON", folder);
        if (GUILayout.Button("Выбрать папку"))
        {
            string path = EditorUtility.OpenFolderPanel("JSON", folder, "");
            if (path.Length > 0) folder = path;
        }
        using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            if (GUILayout.Button("Импортировать в Assets/Items")) Import();
        scroll = EditorGUILayout.BeginScrollView(scroll);
        EditorGUILayout.LabelField(report ?? "", EditorStyles.wordWrappedLabel);
        EditorGUILayout.EndScrollView();
    }

    private void Import()
    {
        try
        {
            string[] files = Directory.GetFiles(folder, "*.json");
            report = files.Length == 0 ? "Нет JSON-файлов" : "";
            foreach (string file in files)
            {
                report += Path.GetFileName(file) + "  ";
                try { report += ImportOne(file); }
                catch (Exception e) { report += "Ошибка: " + e.Message; }
                report += "\n";
            }
            AssetDatabase.SaveAssets();
        }
        catch (Exception e) { report = e.Message; }
    }

    private static string ImportOne(string file)
    {
        var json = JObject.Parse(File.ReadAllText(file), new JsonLoadSettings
        {
            DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
        });
        string kind = (string)json["kind"];
        if (kind != "Repair" && kind != "Cabbage")
            throw new FormatException("kind должен быть Cabbage или Repair");
        if (json["value"]?.Type != JTokenType.Integer || (int)json["value"] < 1)
            throw new FormatException("value должен быть целым положительным числом");

        string path = "Assets/Items/" + Path.GetFileNameWithoutExtension(file) + ".asset";
        var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(path);
        bool create = item == null;
        if (create && File.Exists(path)) throw new IOException("Файл занят другим ассетом");
        if (create) item = CreateInstance<ItemDefinition>();
        else Undo.RecordObject(item, "Import cart item");
        item.kind = kind == "Repair" ? ItemKind.Repair : ItemKind.Cabbage;
        item.value = (int)json["value"];
        if (create) AssetDatabase.CreateAsset(item, path);
        else EditorUtility.SetDirty(item);
        return create ? "создано" : "обновлено";
    }
}
