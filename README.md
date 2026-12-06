# VERA20K CnCNet 插件

渲染器插件在 Windows 客户端的「选项 → 显示」提供 Vulkan 和 DirectX 12，默认使用 Vulkan。在设置页保存后，新启动的 `vera20k.exe` 进程会使用选中的渲染器。已有的 `[Video] VeraGraphicsApi` 设置会继续生效。

## 构建

使用 .NET 10 SDK。客户端需要包含 `settings.control.renderer` 槽位、`IClientSettingsDraft` 和 `GameLaunchOptions.EnvironmentVariables`。当前可从 [客户端功能分支](https://github.com/ppap11404/blazor-cncnet-client/tree/feat/client-settings-polish) 构建兼容版本。

```powershell
dotnet build plugins/Vera20k.Renderer -c Release -p:CncNetClientDir=C:/path/to/client-build
```

`CncNetClientDir` 指向包含 `CnCNetClient.Contracts.dll` 和 `CnCNetClient.Plugin.Abstractions.dll` 的客户端构建目录。

## 安装

将 `plugins/Vera20k.Renderer/bin/Release/net10.0/` 里的 `Vera20k.Renderer.dll` 和 `plugin.ini` 复制到客户端安装根的 `Plugins/vera20k-renderer/`，并把下面的条目加到 `Resources/ClientDefinitions.ini` 的 `[Plugins]` 节中。

```ini
[Plugins]
vera20k-renderer=Plugins/vera20k-renderer
```

客户端的游戏可执行文件应配置为 `vera20k.exe`。重启客户端后即可使用。
