using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace WpfLab8.services;

internal static class SaveCandidates
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static void SaveToFile(string filePath, List<Candidate> candidates) =>
        File.WriteAllText(filePath, JsonSerializer.Serialize(candidates, JsonOptions));

    public static List<Candidate> LoadFromFile(string filePath = "candidates.json") =>
        File.Exists(filePath)
            ? JsonSerializer.Deserialize<List<Candidate>>(File.ReadAllText(filePath)) ?? []
            : [];
}