using CnCNetClient.Contracts;
using CnCNetClient.Plugin.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Vera20k.Renderer;

public sealed class RendererPlugin : ICncNetPlugin
{
    public string Id => "vera20k-renderer";
    public string Name => "VERA20K Renderer";
    public int ApiVersion => 1;

    public void RegisterServices(IPluginContext context)
    {
        if (OperatingSystem.IsWindows())
            context.Services.AddSingleton<GameLauncherBase, RendererLaunchHook>();
    }

    public void RegisterUi(IPluginUiRegistrar ui)
    {
        if (OperatingSystem.IsWindows())
            ui.ReplaceSlot("settings.control.renderer", typeof(RendererSetting));
    }
}

internal static class RendererPreference
{
    internal const string Section = "Video";
    internal const string Key = "VeraGraphicsApi";
    internal const string Default = "vulkan";
    internal const string DirectX12 = "dx12";

    internal static string Normalize(string? value) =>
        string.Equals(value, DirectX12, StringComparison.OrdinalIgnoreCase) ? DirectX12 : Default;
}

internal sealed class RendererLaunchHook(IClientConfiguration configuration, IClientSettings settings)
    : GameLauncherBase
{
    public override void OnBeforeStart(GameLaunchOptions options)
    {
        if (!string.Equals(Path.GetFileName(configuration.GetGameExecutableName()), "vera20k.exe",
                StringComparison.OrdinalIgnoreCase))
            return;

        string preference = settings.GetValue(RendererPreference.Section, RendererPreference.Key, RendererPreference.Default);
        options.EnvironmentVariables["VERA20K_GRAPHICS_API"] = RendererPreference.Normalize(preference);
    }
}
