using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CSharp.Editor
{
    public class ProjectToolsWindow : EditorWindow
    {
        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false, true);
        private static readonly HashSet<string> LuaKeywords = new HashSet<string>
        {
            "and", "break", "do", "else", "elseif", "end", "false", "for", "function", "goto",
            "if", "in", "local", "nil", "not", "or", "repeat", "return", "then", "true", "until", "while"
        };
        private string _exportMessage;
        private MessageType _messageType;

        private readonly List<(string msg, GameObject target)> _sceneIssues = new List<(string, GameObject)>();
        private Scene _checkedScene;
        private int _checkedCount = -1;
        private string _sceneConfigError;
        private Vector2 _scroll;
        private GUIStyle _issueStyle;

        private class CsvTable
        {
            public string FileName;

            public string[] Fields;

            public string[] Types;

            public List<(int LineNumber, string[] Values)> Rows
                = new List<(int, string[])>();
        }

        [MenuItem("Tools/项目开发工具箱")]
        private static void OpenWindow()
        {
            GetWindow<ProjectToolsWindow>("项目开发工具箱").minSize = new Vector2(390, 300);
        }

        private void OnGUI()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUILayout.Label("配置表导出", EditorStyles.boldLabel);
                if (GUILayout.Button("一键校验并导出 Lua 配置表", GUILayout.Height(32)))
                    ExportConfig();

                if (!string.IsNullOrEmpty(_exportMessage))
                    EditorGUILayout.HelpBox(_exportMessage, _messageType);
            }

            GUILayout.Space(6);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                DrawSceneCheck();
            EditorGUILayout.EndScrollView();
        }

        private void DrawSceneCheck()
        {
            Scene scene = SceneManager.GetActiveScene();
            GUILayout.Label($"当前场景  {scene.name}（含未激活物体）", EditorStyles.boldLabel);
            if (GUILayout.Button("场景交互物一键体检", GUILayout.Height(32)))
                CheckScene(scene);

            if (_checkedCount < 0 || _checkedScene != scene)
                return;

            if (_sceneConfigError != null)
                EditorGUILayout.HelpBox(_sceneConfigError, MessageType.Error);

            if (_sceneIssues.Count == 0 && _sceneConfigError == null)
            {
                string result = _checkedCount == 0 ? "当前场景未找到交互物。" : $"体检通过，共检查 {_checkedCount} 个交互物。";
                EditorGUILayout.HelpBox(result, MessageType.Info);
                return;
            }

            GUILayout.Label($"已检查 {_checkedCount} 个交互物，发现 {_sceneIssues.Count} 个场景问题", EditorStyles.boldLabel);
            if (_issueStyle == null)
            {
                _issueStyle = new GUIStyle(EditorStyles.wordWrappedLabel);
                _issueStyle.normal.textColor = EditorGUIUtility.isProSkin
                    ? new Color(1f, 0.45f, 0.42f) : new Color(0.76f, 0.08f, 0.08f);
                _issueStyle.hover.textColor = _issueStyle.normal.textColor;
                _issueStyle.active.textColor = _issueStyle.normal.textColor;
            }

            foreach (var issue in _sceneIssues)
            {
                using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
                using (new EditorGUI.DisabledScope(issue.target == null))
                {
                    bool clicked = GUILayout.Button(issue.msg, _issueStyle, GUILayout.ExpandWidth(true));
                    if (GUILayout.Button("定位", GUILayout.Width(50)) || clicked)
                    {
                        Selection.activeGameObject = issue.target;
                        EditorGUIUtility.PingObject(issue.target);
                    }
                }
            }
        }

        private void CheckScene(Scene scene)
        {
            _sceneIssues.Clear();
            _checkedScene = scene;
            _sceneConfigError = null;
            _scroll = Vector2.zero;

            Dictionary<int, string> types = null;
            try
            {
                types = ReadInteractionTypes();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException
                                       || ex is FormatException || ex is DecoderFallbackException)
            {
                // 表不可用时仍可查重复 ID 和碰撞体，不能把每个物体都误报成缺配置。
                _sceneConfigError = $"{ex.Message}\n本次已跳过配置匹配和联动门检查。";
            }

            var all = UnityEngine.Object.FindObjectsByType<InteractTriggerProxy>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
            var proxies = Array.FindAll(all, p => p.gameObject.scene == scene);
            _checkedCount = proxies.Length;

            // 先找出冲突的 ID，再给冲突组里的每个物体都生成可定位的报警。
            var seen = new HashSet<int>();
            var duplicates = new HashSet<int>();
            foreach (var proxy in proxies)
            {
                if (!seen.Add(proxy.entityId))
                    duplicates.Add(proxy.entityId);
            }

            foreach (var proxy in proxies)
            {
                GameObject target = proxy.gameObject;
                int id = proxy.entityId;
                string label = $"{target.name}  (entityId={id})";
                if (duplicates.Contains(id))
                    _sceneIssues.Add(($"{label}  场景中 entityId 重复", target));

                Collider[] colliders = target.GetComponents<Collider>();
                if (colliders.Length == 0)
                    _sceneIssues.Add(($"{label}  缺少 Collider", target));
                else if (!Array.Exists(colliders, c => c.isTrigger))
                    _sceneIssues.Add(($"{label}  Collider 未勾选 Is Trigger", target));

                if (types == null)
                    continue;
                if (!types.TryGetValue(id, out string type))
                    _sceneIssues.Add(($"{label}  InteractConfig.csv 中找不到此 ID", target));
                else if (type == "Switch" && proxy.linkedTarget == null)
                    _sceneIssues.Add(($"{label}  Switch 未绑定联动门 linkedTarget", target));
            }

            _sceneIssues.Sort((a, b) => string.CompareOrdinal(a.msg, b.msg));
        }

        // 直接读取源表，体检不依赖上一次导出的 Lua，也不会触发导表。
        private static Dictionary<int, string> ReadInteractionTypes()
        {
            CsvTable table = ReadCsv("InteractConfig.csv");
            int idIndex = Array.IndexOf(table.Fields, "id");
            int typeIndex = Array.IndexOf(table.Fields, "type");
            if (idIndex < 0 || typeIndex < 0 || table.Types[idIndex] != "int" || table.Types[typeIndex] != "string")
                throw new FormatException("请检查 InteractConfig.csv 的 id (int) 和 type (string) 表头。");

            var types = new Dictionary<int, string>();
            foreach (var row in table.Rows)
            {
                string type = row.Values[typeIndex];
                if (!int.TryParse(row.Values[idIndex], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id)
                    || string.IsNullOrWhiteSpace(type))
                    throw new FormatException($"{table.FileName} 第{row.LineNumber}行的 id 或 type 无效。");
                if (types.ContainsKey(id))
                    throw new FormatException($"{table.FileName} 第{row.LineNumber}行重复 ID {id}。");
                types.Add(id, type);
            }
            return types;
        }

        private void ReportError(string message)
        {
            _exportMessage = message;
            _messageType = MessageType.Error;
            Debug.LogError(message);
        }

        private void ExportConfig()
        {
            try
            {
                CsvTable itemTable = ReadCsv("ItemConfig.csv");
                if (!ValidateTable(itemTable, out HashSet<int> itemIds))
                    return;

                CsvTable interactTable = ReadCsv("InteractConfig.csv");
                if (!ValidateTable(interactTable, out _)
                    || !ValidateForeignKeys(interactTable, itemIds))
                    return;

                // 两张表都通过校验并生成完整文本后，才开始写文件。
                string itemLua = GenerateLua(itemTable);
                string interactLua = GenerateLua(interactTable);
                WriteLuaFiles(itemLua, interactLua);

                AssetDatabase.Refresh();
                _exportMessage = $"[导表成功] ItemConfig.lua 共 {itemTable.Rows.Count} 条，" +
                                 $"InteractConfig.lua 共 {interactTable.Rows.Count} 条。";
                _messageType = MessageType.Info;
                Debug.Log(_exportMessage);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException
                                       || ex is FormatException || ex is DecoderFallbackException)
            {
                ReportError($"[导表失败] {ex.Message}");
            }
        }

        private static CsvTable ReadCsv(string fileName)
        {
            string path = Path.Combine(Application.dataPath, "ConfigSource", fileName);

            if (!File.Exists(path))
                throw new FileNotFoundException($"文件不存在: {path}");

            string[] lines = File.ReadAllLines(path, Utf8NoBom);

            if (lines.Length < 3)
                throw new FormatException($"{fileName} 表头不完整");

            CsvTable table = new CsvTable();

            table.FileName = fileName;

            int headerLine = 1;
            table.Fields = ReadCsvRow(lines, ref headerLine, fileName);
            headerLine = 2;
            table.Types = ReadCsvRow(lines, ref headerLine, fileName);

            if (table.Fields.Length != table.Types.Length)
                throw new FormatException($"{fileName} 字段数量与类型数量不一致");

            for (int i = 3; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                int lineNumber = i + 1;
                string[] values = ReadCsvRow(lines, ref i, fileName);

                if (values.Length != table.Types.Length)
                    throw new FormatException(
                        $"{fileName} 第{lineNumber}行需要 {table.Fields.Length} 列，实际 {values.Length} 列");

                table.Rows.Add((lineNumber, values));
            }

            return table;
        }

        // Excel 会用双引号包住含逗号或换行的字段，字段中的 "" 表示一个双引号。
        private static string[] ReadCsvRow(string[] lines, ref int lineIndex, string fileName)
        {
            string line = lines[lineIndex];
            if (!line.Contains("\""))
                return line.Split(',');

            int startLine = lineIndex + 1;
            var values = new List<string>();
            var cell = new StringBuilder();
            bool quoted = false;
            for (int i = 0; ; i++)
            {
                if (i == line.Length)
                {
                    if (!quoted)
                    {
                        values.Add(cell.ToString());
                        return values.ToArray();
                    }
                    if (startLine <= 3 || lineIndex + 1 == lines.Length)
                        throw new FormatException($"{fileName} 第{startLine}行双引号未闭合");
                    cell.Append('\n');
                    line = lines[++lineIndex];
                    i = -1;
                    continue;
                }

                char c = line[i];
                if (!quoted && c == ',')
                {
                    values.Add(cell.ToString());
                    cell.Clear();
                }
                else if (!quoted && c == '"' && cell.Length == 0)
                    quoted = true;
                else if (quoted && c == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        cell.Append('"');
                        i++;
                    }
                    else
                    {
                        if (i + 1 < line.Length && line[i + 1] != ',')
                            throw new FormatException($"{fileName} 第{startLine}行引号后应为逗号或行尾");
                        quoted = false;
                    }
                }
                else
                    cell.Append(c);
            }
        }

        private bool ValidateTable(CsvTable table, out HashSet<int> ids)
        {
            ids = new HashSet<int>();

            // 字段名直接参与生成 Lua 代码，拒绝重复字段及非法标识符。
            var names = new HashSet<string>();
            for (int j = 0; j < table.Fields.Length; j++)
            {
                string field = table.Fields[j];
                if (!Regex.IsMatch(field, @"^[a-zA-Z_][a-zA-Z0-9_]*$") || LuaKeywords.Contains(field))
                {
                    ReportError($"[导表失败] {table.FileName} 第2行字段名“{field}”不能用作 Lua 标识符");
                    return false;
                }
                if (!names.Add(field))
                {
                    ReportError($"[导表失败] {table.FileName} 第2行字段 {field} 重复");
                    return false;
                }
                string type = table.Types[j];
                if (type != "int" && type != "float" && type != "string")
                {
                    ReportError($"[导表失败] {table.FileName} 第3行字段 {field} 的类型“{type}”不受支持");
                    return false;
                }
            }

            int idIndex = Array.IndexOf(table.Fields, "id");

            if (idIndex < 0 || table.Types[idIndex] != "int")
            {
                ReportError($"[导表失败] {table.FileName} 缺少合法的int类型id字段");
                return false;
            }

            string[] requiredFields = table.FileName == "InteractConfig.csv"
                ? new[] { "name", "type" }
                : new[] { "name" };

            foreach (string field in requiredFields)
            {
                if (Array.IndexOf(table.Fields, field) < 0)
                {
                    ReportError($"[导表失败] {table.FileName} 第2行缺少必填字段 {field}");
                    return false;
                }
            }

            foreach (var row in table.Rows)
            {
                for (int j = 0; j < table.Fields.Length; j++)
                {
                    string field = table.Fields[j];
                    string type = table.Types[j];
                    string value = row.Values[j];

                    if ((field == "name" || field == "type")
                        && string.IsNullOrWhiteSpace(value))
                    {
                        ReportError(
                            $"[导表失败] {table.FileName} 第{row.LineNumber}行，{field}不能为空"
                        );
                        return false;
                    }

                    if (type == "int")
                    {
                        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number))
                        {
                            ReportError(
                                $"[导表失败] {table.FileName} 第{row.LineNumber}行，{field}不是合法整数"
                            );
                            return false;
                        }

                        if (j == idIndex && !ids.Add(number))
                        {
                            ReportError(
                                $"[导表失败] {table.FileName} 第{row.LineNumber}行，重复ID {number}"
                            );
                            return false;
                        }
                    }
                    else if (type == "float")
                    {
                        if (!float.TryParse(value, NumberStyles.Float,
                                CultureInfo.InvariantCulture, out float number)
                            || float.IsNaN(number) || float.IsInfinity(number))
                        {
                            ReportError(
                                $"[导表失败] {table.FileName} 第{row.LineNumber}行，{field} 必须是有限浮点数，当前值为“{value}”"
                            );
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        private bool ValidateForeignKeys(CsvTable interactTable, HashSet<int> itemIds)
        {
            int rewardIndex = Array.IndexOf(interactTable.Fields, "rewardItemId");
            if (rewardIndex < 0)
            {
                ReportError($"[导表失败] {interactTable.FileName} 第2行缺少字段 rewardItemId");
                return false;
            }

            if (interactTable.Types[rewardIndex] != "int")
            {
                ReportError($"[导表失败] {interactTable.FileName} 第3行 rewardItemId 必须声明为 int");
                return false;
            }

            int idIndex = Array.IndexOf(interactTable.Fields, "id");
            foreach (var row in interactTable.Rows)
            {
                if (!int.TryParse(row.Values[rewardIndex], NumberStyles.Integer, CultureInfo.InvariantCulture, out int rewardItemId))
                {
                    ReportError($"[导表失败] {interactTable.FileName} 第{row.LineNumber}行，rewardItemId 不是合法整数");
                    return false;
                }

                // 0 表示无物品奖励，只校验正数引用。
                if (rewardItemId > 0 && !itemIds.Contains(rewardItemId))
                {
                    ReportError(
                        $"[导表失败] {interactTable.FileName} 第{row.LineNumber}行，实体ID {row.Values[idIndex]} " +
                        $"引用的 rewardItemId={rewardItemId} 在 ItemConfig.csv 中不存在"
                    );
                    return false;
                }
            }

            return true;
        }

        private static string EscapeLuaString(string value)
        {
            return value.Replace("\\", "\\\\")
                        .Replace("\"", "\\\"")
                        .Replace("\r", "\\r")
                        .Replace("\n", "\\n")
                        .Replace("\t", "\\t")
                        .Replace("\0", "\\000");
        }

        private static string FormatLuaValue(string value, string type)
        {
            var culture = CultureInfo.InvariantCulture;
            switch (type)
            {
                case "string":
                    return "\"" + EscapeLuaString(value) + "\"";
                case "int":
                    return int.Parse(value, NumberStyles.Integer, culture).ToString(culture);
                case "float":
                    // Lua 5.3 区分整数和浮点数。5.0 经过格式化后仍应写成浮点数。
                    string number = float.Parse(value, NumberStyles.Float, culture).ToString("R", culture);
                    return number.Contains(".") || number.Contains("E") || number.Contains("e")
                        ? number : number + ".0";
                default:
                    throw new FormatException($"不支持的字段类型 {type}");
            }
        }

        private static string GenerateLua(CsvTable table)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"-- 由 {table.FileName} 自动生成，请修改 CSV 后重新导出。");
            sb.AppendLine("local ReadOnly = require(\"Core.ReadOnly\")");
            sb.AppendLine();
            sb.AppendLine("return ReadOnly({");

            int idIndex = Array.IndexOf(table.Fields, "id");
            foreach (var row in table.Rows)
            {
                string id = FormatLuaValue(row.Values[idIndex], "int");
                sb.Append("    [").Append(id).AppendLine("] = {");
                for (int j = 0; j < table.Fields.Length; j++)
                {
                    string value = FormatLuaValue(row.Values[j], table.Types[j]);
                    sb.Append("        ").Append(table.Fields[j]).Append(" = ").Append(value).AppendLine(",");
                }
                sb.AppendLine("    },");
            }

            sb.AppendLine("})");
            return sb.ToString();
        }

        private static void WriteLuaFiles(string itemLua, string interactLua)
        {
            string dir = Path.Combine(Application.dataPath, "LuaScripts", "Config");
            Directory.CreateDirectory(dir);
            string itemPath = Path.Combine(dir, "ItemConfig.lua");
            string interactPath = Path.Combine(dir, "InteractConfig.lua");

            // 临时文件与目标文件放在同一目录，替换时保留原有的 Unity .meta。
            string temp = Path.Combine(dir, "." + Guid.NewGuid().ToString("N"));
            string itemTemp = temp + ".item.tmp";
            string interactTemp = temp + ".interact.tmp";
            string backup = temp + ".item.bak";
            try
            {
                File.WriteAllText(itemTemp, itemLua, Utf8NoBom);
                File.WriteAllText(interactTemp, interactLua, Utf8NoBom);

                bool hadItems = File.Exists(itemPath);
                if (hadItems)
                    File.Replace(itemTemp, itemPath, backup);
                else
                    File.Move(itemTemp, itemPath);

                try
                {
                    if (File.Exists(interactPath))
                        File.Replace(interactTemp, interactPath, null);
                    else
                        File.Move(interactTemp, interactPath);
                }
                catch
                {
                    // 第二份替换失败时，恢复第一份，避免两张表版本不一致。
                    if (hadItems)
                        File.Replace(backup, itemPath, null);
                    else
                        File.Delete(itemPath);
                    throw;
                }

                if (hadItems)
                    File.Delete(backup);
            }
            finally
            {
                File.Delete(itemTemp);
                File.Delete(interactTemp);
            }
        }
    }
}
