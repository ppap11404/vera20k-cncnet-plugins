# 余烬之城 · AFTERFALL

[下载 1.1.2 插件包](https://github.com/ppap11404/vera20k-cncnet-plugins/releases/download/afterfall-v1.1.2/Oreo-Afterfall-1.1.2.zip) · [安装与使用说明](plugins/oreo-afterfall/README.md) · [插件中心条目](plugins/oreo-afterfall/catalog-entry.json)

![海战主菜单](plugins/oreo-afterfall-preview.jpg)

---

# vera2mod20k 客户端兼容插件

此插件让 Windows 版 [Blazor CnCNet Client（适配版）](https://github.com/ppap11404/blazor-cncnet-client) 的设置中心支持 [vera2mod20k](https://github.com/ppap11404/vera2mod20k)。游戏的可执行文件名仍为 `vera20k.exe`，客户端按该文件名启用这些设置。

## 设置

使用右下角的「保存设置」保存修改。直接返回会丢弃草稿。

- **显示**可选 Vulkan 或 DirectX 12。Windows 下默认按 Vulkan → DirectX 12 → OpenGL 的顺序尝试启动，选择 DirectX 12 后则优先尝试 DirectX 12，再尝试 Vulkan 和 OpenGL。渲染器选择在下次启动游戏时生效。此页也可设置游戏分辨率、全屏、垂直同步、性能统计和鼠标滚轮缩放。分辨率写入 `VERA.INI` 的 `[VERA] GameResolution`，自动模式由游戏检测显示器。滚轮开关控制普通玩家，观察者默认可以缩放。
- **音频**的「游戏音乐」控制进入游戏房间后是否继续播放客户端主菜单音乐，默认开启。已有明确选择会保留。
- **游戏**提供 1 到 5 档速度、游戏语言、难度、队伍颜色强度和建筑生产队列。首次缺少游戏语言设置时使用简体中文（`zh-CN`），已有语言设置会保留。滑条在拖动时即时更新数字。
- **网络**的启动自动连接默认关闭，保留用户保存的显式设置。组件页在此设置中心隐藏。

## 兼容版本与构建

本页以适配版客户端 [`bb33330`](https://github.com/ppap11404/blazor-cncnet-client/commit/bb333302278902e7d3a643688d00878731725d70) 和 vera2mod20k [`9c6aa67`](https://github.com/ppap11404/vera2mod20k/commit/9c6aa67ac1ecddb3590db31fe10db11e0437c98e) 为核对基准。插件使用版本 `1` 的客户端插件 API，以及适配版客户端提供的设置扩展接口。

在仓库根目录使用 .NET 10 SDK 和适配版客户端的构建产物进行构建。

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

设置有效的 `VERA20K_GRAPHICS_API` 或 `WGPU_BACKEND` 后，游戏会只尝试该变量指定的渲染器。两者同时有效时，`VERA20K_GRAPHICS_API` 优先。
