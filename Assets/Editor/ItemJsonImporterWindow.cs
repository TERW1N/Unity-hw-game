using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using UnityEditor;
using UnityEngine;

public sealed class ItemJsonImporterWindow : EditorWindow
{
    public const string DefaultSource = "Assets/Data/ItemJSON";
    public const string DefaultOutput = "Assets/Data/Items";
    private const string InvalidExample = "Assets/Data/ItemJSON_InvalidExample";
    private string source = DefaultSource;
    private string output = DefaultOutput;
    private ImportReport lastReport;
    private Vector2 scroll;

    public sealed class ImportReport
    {
        public readonly Dictionary<string, ItemDefinition> Items = new(StringComparer.OrdinalIgnoreCase);
        public readonly List<string> Errors = new();
        public bool Success => Errors.Count == 0;
    }

    // Временные данные строк до успешной проверки всей папки
    private sealed class Row
    {
        public string id, ru, en, path;
        public ItemType type;
        public int cabbages;
        public float repair, speed, slow, spin;
        public Sprite icon;
        public ItemDefinition existing;
    }

    [MenuItem("Tools/Item JSON Importer")]
    public static void OpenWindow()
    {
        GetWindow<ItemJsonImporterWindow>("Item JSON Importer").minSize = new Vector2(470f, 220f);
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Предметы из JSON", EditorStyles.boldLabel);
        source = EditorGUILayout.TextField("Папка с JSON", source);
        output = EditorGUILayout.TextField("Папка с предметами", output);
        EditorGUILayout.Space();
        if (GUILayout.Button("Импортировать", GUILayout.Height(32)))
            lastReport = ImportFolder(source, output);
        if (GUILayout.Button("Проверить ошибочный пример"))
            lastReport = ImportFolder(InvalidExample, output);

        if (lastReport == null) return;
        EditorGUILayout.Space();
        EditorGUILayout.HelpBox($"Импортировано: {lastReport.Items.Count}. Ошибок: {lastReport.Errors.Count}.",
            lastReport.Success ? MessageType.Info : MessageType.Error);
        scroll = EditorGUILayout.BeginScrollView(scroll);
        foreach (var error in lastReport.Errors)
            EditorGUILayout.LabelField(error, EditorStyles.wordWrappedLabel);
        EditorGUILayout.EndScrollView();
    }

    public static ImportReport ImportFolder(string sourceFolder, string outputFolder)
    {
        var report = new ImportReport();
        try
        {
            string folder = AssetFolder(outputFolder);
            string[] files = Directory.GetFiles(AssetFolder(sourceFolder), "*.json");
            if (files.Length == 0) throw new InvalidDataException("В папке нет JSON-файлов.");
            Array.Sort(files, StringComparer.Ordinal);
            var existing = IndexById(folder);
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var rows = new List<Row>();
            foreach (string file in files)
            {
                try
                {
                    var row = Parse(File.ReadAllText(file, new UTF8Encoding(false, true)));
                    if (!ids.Add(row.id)) throw new InvalidDataException($"Повтор id «{row.id}».");
                    existing.TryGetValue(row.id, out row.existing);
                    row.path = row.existing ? AssetDatabase.GetAssetPath(row.existing) : $"{folder}/{row.id}.asset";
                    var occupied = AssetDatabase.LoadMainAssetAtPath(row.path);
                    if (occupied != row.existing || (!row.existing && (File.Exists(row.path) || Directory.Exists(row.path))))
                        throw new InvalidDataException($"Путь занят другим объектом: {row.path}");
                    rows.Add(row);
                }
                catch (Exception e) { report.Errors.Add($"{Path.GetFileName(file)} — {e.Message}"); }
            }

            if (report.Success)
            {
                if (!AssetDatabase.IsValidFolder(folder))
                {
                    Directory.CreateDirectory(folder);
                    AssetDatabase.Refresh();
                }
                Save(rows, report);
            }
        }
        catch (Exception e)
        {
            report.Items.Clear();
            report.Errors.Add(e.Message);
        }
        return report;
    }

    private static string AssetFolder(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new InvalidDataException("Пустой путь.");
        string absolute = Path.GetFullPath(path.Trim()).Replace('\\', '/').TrimEnd('/');
        string assets = Application.dataPath;
        if (absolute != assets && !absolute.StartsWith(assets + "/", StringComparison.Ordinal))
            throw new InvalidDataException("Укажите папку внутри Assets.");
        return "Assets" + absolute.Substring(assets.Length);
    }

    private static Dictionary<string, ItemDefinition> IndexById(string folder)
    {
        var index = new Dictionary<string, ItemDefinition>(StringComparer.OrdinalIgnoreCase);
        if (!AssetDatabase.IsValidFolder(folder)) return index;
        foreach (string guid in AssetDatabase.FindAssets("t:ItemDefinition", new[] { folder }))
        {
            var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(AssetDatabase.GUIDToAssetPath(guid));
            if (!item || string.IsNullOrWhiteSpace(item.Id)) continue;
            if (index.ContainsKey(item.Id)) throw new InvalidDataException($"В папке уже есть два предмета «{item.Id}».");
            index.Add(item.Id, item);
        }
        return index;
    }

    private static Row Parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) throw new InvalidDataException("Пустой JSON.");
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object) throw new InvalidDataException("Ожидается JSON-объект.");
        var names = new HashSet<string>();
        foreach (var field in root.EnumerateObject())
            if (!names.Add(field.Name)) throw new InvalidDataException($"Повтор поля {field.Name}.");

        string Required(string key)
        {
            if (!root.TryGetProperty(key, out var prop) || prop.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(prop.GetString())) throw new InvalidDataException($"Не заполнено поле {key}.");
            return prop.GetString().Trim();
        }

        float Number(string key)
        {
            if (!root.TryGetProperty(key, out var prop)) return 0f;
            if (prop.ValueKind != JsonValueKind.Number || !prop.TryGetSingle(out float value) ||
                !float.IsFinite(value) || value < 0f) throw new InvalidDataException($"Неверное число в {key}.");
            return value;
        }

        string id = Required("id");
        foreach (char c in id)
            if (!char.IsLetterOrDigit(c) && c != '-' && c != '_')
                throw new InvalidDataException($"Недопустимый символ в id «{id}».");

        string type = Required("itemType");
        if (int.TryParse(type, out _) || !Enum.TryParse<ItemType>(type, true, out var kind) ||
            !string.Equals(kind.ToString(), type, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"Неизвестный itemType «{type}».");

        var row = new Row
        {
            id = id, type = kind, ru = Required("displayNameRu"), en = Required("displayNameEn"),
            repair = Number("repairAmount"), speed = Number("moveSpeedBonus"),
            slow = Number("decaySlowPercent"), spin = Number("auraSpinSpeedBonus")
        };
        if (root.TryGetProperty("cabbageAmount", out var amount) &&
            (amount.ValueKind != JsonValueKind.Number || !amount.TryGetInt32(out row.cabbages) || row.cabbages < 0))
            throw new InvalidDataException("Некорректное целое число cabbageAmount.");
        if (kind == ItemType.Cabbage && row.cabbages <= 0)
            throw new InvalidDataException("Для капусты требуется cabbageAmount >= 1.");
        if (row.slow > 0.8f) throw new InvalidDataException("decaySlowPercent превышает 0.8.");

        if (root.TryGetProperty("iconPath", out var path) && !string.IsNullOrWhiteSpace(path.GetString()))
        {
            string iconPath = path.GetString().Trim();
            if (!iconPath.StartsWith("Assets/", StringComparison.Ordinal) || iconPath.Contains(".."))
                throw new InvalidDataException($"Неверный путь к иконке: {iconPath}");
            row.icon = AssetDatabase.LoadAssetAtPath<Sprite>(iconPath);
            if (!row.icon) throw new InvalidDataException($"Не найден Sprite: {iconPath}");
        }
        return row;
    }

    private static void Save(List<Row> rows, ImportReport report)
    {
        var snapshots = new Dictionary<ItemDefinition, string>();
        var created = new List<string>();
        try
        {
            foreach (var row in rows)
            {
                var item = row.existing ? row.existing : CreateInstance<ItemDefinition>();
                if (row.existing) snapshots.Add(item, EditorJsonUtility.ToJson(item));
                item.ApplyImportedData(row.id, row.type, row.ru, row.en, row.cabbages,
                    row.repair, row.speed, row.slow, row.spin, row.icon);
                if (!row.existing)
                {
                    AssetDatabase.CreateAsset(item, row.path);
                    if (!EditorUtility.IsPersistent(item)) throw new IOException($"Не записан {row.path}.");
                    created.Add(row.path);
                }
                EditorUtility.SetDirty(item);
                report.Items.Add(row.id, item);
            }
            AssetDatabase.SaveAssets();
        }
        catch (Exception error)
        {
            report.Items.Clear();
            report.Errors.Add($"Сбой сохранения: {error.Message}");
            foreach (var previous in snapshots)
            {
                EditorJsonUtility.FromJsonOverwrite(previous.Value, previous.Key);
                EditorUtility.SetDirty(previous.Key);
            }
            foreach (var path in created)
                if (!AssetDatabase.DeleteAsset(path)) report.Errors.Add($"Не удалось отменить создание {path}.");
            if (snapshots.Count > 0) AssetDatabase.SaveAssets();
        }
    }
}
