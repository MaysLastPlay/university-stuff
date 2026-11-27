using System.IO;
using System.Text.Json;

namespace WpfLab7.data;

public static class UserStorage
{
    private const string userPath = "users.json";
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static List<User> Load()
    {
        if (!File.Exists(userPath)) return [];
        string json = File.ReadAllText(userPath);
        return string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<User>>(json) ?? [];
    }

    public static void Save(List<User> users) =>
        File.WriteAllText(userPath, JsonSerializer.Serialize(users, JsonOptions));
}