# 余烬之城 · AFTERFALL 1.1.2

适用于 Oreo 的 Blazor CnCNet 客户端，使用插件 API 1。插件 ID 为 `oreo-afterfall`。

[下载主题 ZIP](https://github.com/ppap11404/vera20k-cncnet-plugins/releases/download/afterfall-v1.1.2/Oreo-Afterfall-1.1.2.zip) · [主菜单预览](https://github.com/ppap11404/vera20k-cncnet-plugins/blob/afterfall-v1.1.2/plugins/oreo-afterfall-preview.jpg) · [发布页与校验文件](https://github.com/ppap11404/vera20k-cncnet-plugins/releases/tag/afterfall-v1.1.2)

## 体验

- 海战背景、曳光弹与燃烧的舰船。设置、战役和遭遇战等页面使用磨损、焦黑的舰舱钢板纹理。
- 悬停播放拉栓声。点击时在落点播放钢板击穿动画与撞击声，再执行原菜单操作。支持键盘和系统减少动画选项。
- 左下角「战地影像」可展开原版视频，更新入口和顶部菜单仍可用。
- 在「设置 → 显示 → 界面主题」点击「余烬之城」即可切换，关闭会恢复原主题和原声。
- 支持「客户端音量」的客户端可在「设置 → 音频」同时调节悬停与点击音量，保存后生效。旧版客户端仍按自身的悬停音量规则播放。此包不替换客户端程序。

## 安装与更新

插件中心已有「余烬之城」时，选择它并点击「下载并安装」或「更新」，然后重启客户端。需要卸载时，选择「卸载」并重启。

如果目录还没有此条目，下载发布页的 `Oreo-Afterfall-1.1.2.zip` 与 `install_afterfall.py`，放在同一目录。关闭客户端，在该目录使用 Python 3.9 或以上版本运行以下命令。请将示例路径换成包含 ClientApp、Plugins、Resources 的客户端根目录。

```powershell
python install_afterfall.py "D:\Games\Oreo-CnCNet"
```

安装程序校验 ZIP，备份原登记文件和已有主题，更新本地插件目录。安装完成后启动客户端即可。运行主题本身无需 Python。

## 插件中心维护

将发布页的 `catalog-entry.json` 对象按 ID 合入现有 `plugin-catalog.json` 的 `plugins` 数组，保留其他条目。安装包使用发布页的主题 ZIP，GitHub 自动生成的仓库源码包包含其他插件。

本插件包含 CSS、JavaScript、本地 SVG、WebP 及两份 24 位 WAV 音效。场景与钢板底图使用 GPT Image 生成。包内不含游戏程序、客户端 DLL、玩家配置或存档。
