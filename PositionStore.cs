using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Katalog;

public static class PositionStore
{
    public static string GetDataFilePath()
    {
        string? dir = TryFindProjectDirectory(AppContext.BaseDirectory);
        dir ??= TryFindProjectDirectory(Environment.CurrentDirectory);
        dir ??= Environment.CurrentDirectory;
        return Path.Combine(dir, "dane", "pozycje.txt");
    }

    public static List<PositionEntry> LoadPositions()
    {
        string path = GetDataFilePath();
        if (!File.Exists(path))
        {
            return new List<PositionEntry>();
        }

        string[] lines = File.ReadAllLines(path, Encoding.UTF8);
        var result = new List<PositionEntry>();

        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            PositionEntry? entry = ParseLine(line);
            if (entry != null)
            {
                result.Add(entry);
            }
        }

        return result;
    }

    public static void SavePositions(IReadOnlyList<PositionEntry> positions)
    {
        string path = GetDataFilePath();
        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var lines = positions.Select(p => $"{p.Title};{p.Year.ToString(CultureInfo.InvariantCulture)};{p.Rating.ToString(CultureInfo.InvariantCulture)}");
        File.WriteAllLines(path, lines, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    private static PositionEntry? ParseLine(string line)
    {
        string[] parts = line.Split(';');
        if (parts.Length != 3)
        {
            return null;
        }

        string title = parts[0].Trim();
        bool yearOk = int.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int year);
        bool ratingOk = int.TryParse(parts[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int rating);

        if (string.IsNullOrWhiteSpace(title) || !yearOk || !ratingOk)
        {
            return null;
        }

        return new PositionEntry(title, year, rating);
    }

    private static string? TryFindProjectDirectory(string start)
    {
        try
        {
            var current = new DirectoryInfo(start);
            for (int i = 0; i < 8 && current != null; i++)
            {
                bool hasCsproj = current.EnumerateFiles("*.csproj").Any();
                if (hasCsproj)
                {
                    return current.FullName;
                }

                current = current.Parent;
            }
        }
        catch
        {
            return null;
        }

        return null;
    }
}
