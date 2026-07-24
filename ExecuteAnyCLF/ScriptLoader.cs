using System.Collections.Concurrent;

namespace Opcenter.Execution.Services.ExecuteAnyCLF;

/// <summary>
/// 加载 <c>ExecuteAnyCLF/Scripts/*.clf</c> 嵌入资源；首次读取后缓存。
/// </summary>
public static class ScriptLoader
{
    private const string ResourcePrefix = "Opcenter.Execution.Services.ExecuteAnyCLF.Scripts.";

    private static readonly ConcurrentDictionary<string, string> Cache =
        new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// 按脚本名加载嵌入资源，例如 <c>JsonEcho</c> 或 <c>JsonEcho.clf</c>；首次读取后缓存。
    /// </summary>
    /// <param name="scriptName">脚本名，可带或不带 <c>.clf</c> 扩展名。</param>
    /// <returns>脚本文本（已 Trim）。</returns>
    public static string Load(string scriptName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scriptName);

        var cacheKey = NormalizeName(scriptName);
        return Cache.GetOrAdd(cacheKey, static key => ReadEmbedded(key));
    }

    /// <summary>
    /// 列出已嵌入的 ExecuteAny 脚本名（不含扩展名）。
    /// </summary>
    public static IReadOnlyList<string> ListNames()
    {
        var assembly = typeof(ScriptLoader).Assembly;
        return assembly.GetManifestResourceNames()
            .Where(n => n.StartsWith(ResourcePrefix, StringComparison.Ordinal)
                        && n.EndsWith(".clf", StringComparison.OrdinalIgnoreCase))
            .Select(n => Path.GetFileNameWithoutExtension(n[ResourcePrefix.Length..]))
            .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    /// <summary>
    /// 去掉可选的 <c>.clf</c> 后缀，统一缓存键与资源名。
    /// </summary>
    /// <param name="scriptName">原始脚本名。</param>
    /// <returns>不含扩展名的脚本名。</returns>
    private static string NormalizeName(string scriptName)
    {
        return scriptName.EndsWith(".clf", StringComparison.OrdinalIgnoreCase)
            ? scriptName[..^4]
            : scriptName;
    }

    private static string ReadEmbedded(string scriptName)
    {
        var resourceName = ResourcePrefix + scriptName + ".clf";
        var assembly = typeof(ScriptLoader).Assembly;

        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new FileNotFoundException(
                $"ExecuteAny script not found: {scriptName}. Expected embedded resource '{resourceName}'.",
                resourceName);

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd().Trim();
    }
}
