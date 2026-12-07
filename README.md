# VERA20K CnCNet 插件

渲染器插件在 Windows 客户端的「选项 → 显示」提供 Vulkan 和 DirectX 12。选择后点击「应用渲染器」，插件把选择保存到游戏的 `VERA.INI` 中，新启动的 VERA20K 进程会读取 `[VERA] GraphicsAPI`。默认使用 Vulkan。

在「选项 → 显示」点击「应用显示设置」，可为下次启动选择分辨率、全屏、垂直同步和性能统计。全屏沿用桌面显示模式，游戏按所选分辨率渲染。所选尺寸超出屏幕时使用桌面分辨率。

「选项 → 游戏」的 VERA20K 游戏偏好也通过这个插件保存。点击「应用游戏偏好」后，下次启动游戏会读取语言、默认难度、队伍色强度、建筑生产队列、原版 AI、结局表现及高清地图预览等设置。

## 构建

使用 .NET 10 SDK 和 [Blazor CnCNet Client](https://github.com/hejiajun107/blazor-cncnet-client) 的标准构建产物。插件使用客户端已有的 `settings.option.renderer`、`page.settings.display` 和 `page.settings.game` 槽位。

```powershell
dotnet build plugins/Vera20k.Renderer -c Release -p:CncNetClientDir=C:/path/to/client-build
```

`CncNetClientDir` 指向包含 `CnCNetClient.Contracts.dll`、`CnCNetClient.Core.dll`、`CnCNetClient.Plugin.Abstractions.dll` 和 `CnCNetClient.Tools.dll` 的客户端构建目录。

## 安装

将 `plugins/Vera20k.Renderer/bin/Release/net10.0/` 里的 `Vera20k.Renderer.dll`、`plugin.ini` 和 `renderer.css` 复制到客户端安装根的 `Plugins/vera20k-renderer/`，并把下面的条目加到 `Resources/ClientDefinitions.ini` 的 `[Plugins]` 节中。

```ini
[Plugins]
vera20k-renderer=Plugins/vera20k-renderer
```

客户端的游戏可执行文件应配置为 `vera20k.exe`。先启动一次游戏以生成 `VERA.INI`，然后重启客户端。

插件默认读取 `%LOCALAPPDATA%/VERA20k/VERA.INI`。如果在游戏 `config.toml` 里改过 `[paths] settings_dir`，请在插件 `plugin.ini` 的 `[Renderer]` 节中设置 `ProfilePath`，填写 `VERA.INI` 的绝对路径或相对于游戏目录的路径。游戏和客户端分开安装且 `settings_dir="."` 时，填写 `ProfilePath=VERA.INI`。

如设置过 `VERA20K_GRAPHICS_API` 或 `WGPU_BACKEND` 环境变量，游戏会优先读取这些覆盖值。
