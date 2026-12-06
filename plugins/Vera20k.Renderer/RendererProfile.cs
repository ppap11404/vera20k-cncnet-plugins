using System.Text;
using System.Text.RegularExpressions;
using CnCNetClient.Core;
using CnCNetClient.Tools;

namespace Vera20k.Renderer;

internal sealed class RendererProfile(string pluginDirectory)
{
    internal const string Vulkan = "vulkan";
    internal const string DirectX12 = "dx12";

    private static readonly Regex Section = new(@"^(?:\xEF\xBB\xBF)?[ \t]*\[([^\]\r\n]+)\][^\r\n]*(?:\r?\n|$)", RegexOptions.Multiline);
    private static readonly Regex GraphicsApi = new(@"^([ \t]*GraphicsAPI[ \t]*=[ \t]*)([^;\r\n]*?)([ \t]*(?:;[^\r\n]*)?)(?=\r?$)",
        RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    internal static string Normalize(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        "dx12" or "d3d12" or "directx12" or "directx 12" => DirectX12,
        _ => Vulkan
    };

    internal string Read()
    {
        var profile = ReadProfile(GetPath());
        var (_, section) = FindSection(profile);
        return Normalize(GraphicsApi.Match(section).Groups[2].Value);
    }

    internal void Save(string renderer)
    {
        string path = GetPath();
        string profile = ReadProfile(path);
        string newline = profile.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        var (start, section) = FindSection(profile);
        string value = Normalize(renderer);
        string setting = "GraphicsAPI=" + value + newline;
        string updated;

        if (start < 0)
        {
            var separator = profile.Length > 0 && !profile.EndsWith('\n') ? newline : "";
            updated = profile + separator + "[VERA]" + newline + setting;
        }
        else
        {
            var existing = GraphicsApi.Match(section);
            string changed = existing.Success
                ? GraphicsApi.Replace(section, match => match.Groups[1].Value + value + match.Groups[3].Value, 1)
                : setting + section;
            string suffix = profile[(start + section.Length)..];
            string separator = profile[start - 1] == '\n' ? "" : newline;
            updated = profile[..start] + separator + changed + suffix;
            if (!updated.EndsWith('\n'))
                updated += newline;
        }

        if (updated == profile)
            return;

        // Stage beside the profile so replacement is atomic. Preserve all other bytes in the file.
        string staged = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllBytes(staged, Encoding.Latin1.GetBytes(updated));
            File.Replace(staged, path, null);
        }
        finally
        {
            File.Delete(staged);
        }
    }

    private string GetPath()
    {
        var descriptor = new IniFile(Path.Combine(pluginDirectory, "plugin.ini"), applyBaseIni: false);
        string configured = descriptor.GetStringValue("Renderer", "ProfilePath", "").Trim();
        return configured.Length == 0
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VERA20k", "VERA.INI")
            : Path.GetFullPath(Environment.ExpandEnvironmentVariables(configured), ProgramConstants.GamePath);
    }

    // The INI syntax is ASCII. A byte-for-character read keeps comments and localized values intact.
    private static string ReadProfile(string path) => Encoding.Latin1.GetString(File.ReadAllBytes(path));

    private static (int Start, string Contents) FindSection(string profile)
    {
        Match header = Section.Match(profile);
        while (header.Success)
        {
            Match next = header.NextMatch();
            if (string.Equals(header.Groups[1].Value.Trim(), "VERA", StringComparison.OrdinalIgnoreCase))
            {
                int start = header.Index + header.Length;
                return (start, profile[start..(next.Success ? next.Index : profile.Length)]);
            }
            header = next;
        }
        return (-1, "");
    }
}
