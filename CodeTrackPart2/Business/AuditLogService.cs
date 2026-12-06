using System.Text;

namespace CodeTrackPart2.Business;

public class AuditLogService
{
    public async Task<List<string>> SearchByGroupAsync(string filePath, string groupName)
    {
        var matchedLines = new List<string>();

        if (!File.Exists(filePath))
            return matchedLines;

        using var reader = new StreamReader(filePath, Encoding.UTF8);

        string? line;
        while ((line = await reader.ReadLineAsync()) != null)
        {
            if (line.Contains($"| {groupName} |", StringComparison.OrdinalIgnoreCase))
            {
                matchedLines.Add(line);
            }
        }

        return matchedLines;
    }
}
