# VERA20K CnCNet 插件

插件在 Windows 上为启动 `vera20k.exe` 的客户端扩展设置中心。选项由右下角的「保存设置」统一提交。直接返回会丢弃草稿。

- **显示**可选 Vulkan 或 DirectX 12，默认 Vulkan。可设置游戏分辨率、全屏、垂直同步、性能统计和鼠标滚轮缩放。下次启动时，游戏优先读取 `[VERA] GameResolution`。自动模式由游戏检测显示器。滚轮开关控制普通玩家，观察者仍默认可以缩放。
- **音频**的「游戏音乐」控制进入游戏房间后是否继续播放客户端音乐，默认开启。已有明确选择会保留。
- **游戏**提供 1 到 5 档速度、游戏语言、难度、队伍颜色强度和建筑生产队列。语言默认「中文（中国）」。滑条在拖动时即时更新数字。
- **网络**的启动自动连接默认关闭，保留用户保存的显式设置。组件页在此设置中心隐藏。

## 构建

使用 .NET 10 SDK 和 [Blazor CnCNet Client](https://github.com/hejiajun107/blazor-cncnet-client) 的构建产物。插件使用客户端已有的设置槽位和插件样式、脚本注入接口。

```powershell
dotnet build plugins/Vera20k.Renderer -c Release -p:CncNetClientDir=C:/path/to/client-build
```

`CncNetClientDir` 指向包含 `BlazorCncnetClient.dll`、`CnCNetClient.Contracts.dll`、`CnCNetClient.Core.dll`、`CnCNetClient.Plugin.Abstractions.dll` 和 `CnCNetClient.Tools.dll` 的客户端构建目录。

## 安装

将 `plugins/Vera20k.Renderer/bin/Release/net10.0/` 里的 `Vera20k.Renderer.dll`、`plugin.ini`、`renderer.css`、`settings.js` 和 `settings.zh-CN.ini` 复制到客户端安装根的 `Plugins/vera20k-renderer/`，并把下面的条目加到 `Resources/ClientDefinitions.ini` 的 `[Plugins]` 节中。

```ini
[Plugins]
vera20k-renderer=Plugins/vera20k-renderer
```

客户端的游戏可执行文件应配置为 `vera20k.exe`。安装插件后重启客户端。

插件默认读取 `%LOCALAPPDATA%/VERA20k/VERA.INI`。如果在游戏 `config.toml` 里改过 `[paths] settings_dir`，请在插件 `plugin.ini` 的 `[Renderer]` 节中设置 `ProfilePath`，填写 `VERA.INI` 的绝对路径或相对于游戏目录的路径。游戏和客户端分开安装且 `settings_dir="."` 时，填写 `ProfilePath=VERA.INI`。

如设置过 `VERA20K_GRAPHICS_API` 或 `WGPU_BACKEND` 环境变量，游戏会优先读取这些覆盖值。
