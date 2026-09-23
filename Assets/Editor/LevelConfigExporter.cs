using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>将 Excel 可直接编辑/另存的 CSV 关卡表导出为运行时 JSON。</summary>
public static class LevelConfigExporter
{
    private const string CsvPath = "Assets/关卡配置/levels.csv";
    private const string JsonPath = "Assets/Resources/LevelConfigs/levels.json";

    [MenuItem("Tools/NumberJC/导出关卡配置 CSV 到 JSON")]
    public static void Export()
    {
        if (!File.Exists(CsvPath))
        {
            Debug.LogError("找不到关卡配置表：" + CsvPath);
            return;
        }

        string[] lines = File.ReadAllLines(CsvPath);
        List<LevelData> levels = new List<LevelData>();

        for (int lineIndex = 1; lineIndex < lines.Length; lineIndex++)
        {
            string line = lines[lineIndex].Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;

            string[] columns = line.Split(',');
            if (columns.Length != 4)
            {
                throw new FormatException($"关卡表第 {lineIndex + 1} 行应包含 4 列。");
            }

            levels.Add(new LevelData
            {
                levelId = ParsePositiveInt(columns[0], lineIndex, "levelId"),
                targetScore = ParsePositiveInt(columns[1], lineIndex, "targetScore"),
                targetNumbers = ParseArray(columns[2], lineIndex, "targetNumbers"),
                initialBalls = ParseArray(columns[3], lineIndex, "initialBalls")
            });
        }

        LevelDatabase database = new LevelDatabase { levels = levels.ToArray() };
        string directory = Path.GetDirectoryName(JsonPath);
        if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
        File.WriteAllText(JsonPath, JsonUtility.ToJson(database, true));
        AssetDatabase.ImportAsset(JsonPath, ImportAssetOptions.ForceUpdate);
        Debug.Log($"已导出 {levels.Count} 个关卡到 {JsonPath}");
    }

    private static int ParsePositiveInt(string value, int lineIndex, string fieldName)
    {
        int result;
        if (!int.TryParse(value.Trim(), out result) || result <= 0)
        {
            throw new FormatException($"关卡表第 {lineIndex + 1} 行的 {fieldName} 必须是正整数。");
        }
        return result;
    }

    private static int[] ParseArray(string value, int lineIndex, string fieldName)
    {
        string[] parts = value.Trim().Split('|');
        int[] result = new int[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            if (!int.TryParse(parts[i].Trim(), out result[i]))
            {
                throw new FormatException($"关卡表第 {lineIndex + 1} 行的 {fieldName} 包含非整数值。");
            }
        }
        return result;
    }
}
