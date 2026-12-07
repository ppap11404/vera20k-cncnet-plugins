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
        var directory = context.PluginDirectory;
        context.Services.AddSingleton(_ => new RendererProfile(directory));
    }

    public void RegisterUi(IPluginUiRegistrar ui)
    {
        if (OperatingSystem.IsWindows())
        {
            ui.ContributeSlot("settings.option.renderer", typeof(RendererSetting));
            ui.ContributeSlot("page.settings.game", typeof(GamePreferences));
            ui.ContributeSlot("page.settings.display", typeof(DisplayPreferences));
        }
    }
}
