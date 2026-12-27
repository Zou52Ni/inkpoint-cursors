# Inkpoint 鼠标指针

[English](README.md) · 简体中文 · [下载最新版](https://github.com/Zou52Ni/inkpoint-cursors/releases/latest)

这套指针采用黑色主体、白色细描边、圆角箭头和短食指手形，覆盖 **17 种 Windows 系统指针**。配套的 **Chrome 和 Edge 扩展**还能替换 **11 种网页指针**，包括图片放大镜和调整分栏宽度的双箭头。

![浅色与深色背景下的指针效果，最下方为 48 像素的网页指针](docs/preview.zh-CN.png)

## 先试用

解压 Windows 版压缩包，用 Chrome 或 Edge 打开 `Preview.html`，点击右上方的“简体中文”。将鼠标移到方格内，切换“Inkpoint”和“浏览器默认”，也可以勾选“深色背景”。试用页仅在本地运行，只改变方格内的指针。请把 `extension` 文件夹留在 HTML 文件旁边。

## 安装和恢复

1. 从[发布页](https://github.com/Zou52Ni/inkpoint-cursors/releases/latest)下载文件名包含 **Windows** 的 ZIP，完整解压。
2. 查看脚本后，双击 `Install.zh-CN.cmd`，将当前用户的指针方案切换为 **Inkpoint**。安装程序会先验证文件并备份原设置，无需管理员权限，也没有常驻程序。
3. 双击 `Restore.zh-CN.cmd` 切回之前的配置。Inkpoint 方案会保留在“鼠标属性 → 指针”中。默认英文入口为 `Install.cmd` 和 `Restore.cmd`。

安装文件和备份 `previous.json` 保存在 `%LOCALAPPDATA%\Microsoft\Windows\Cursors\Inkpoint`。已使用 Inkpoint 时再次安装会保留备份。从其他方案切换过来时，安装程序会保存这次切换前的设置。请保留原方案的指针文件。

如果同名的 **Inkpoint** 方案引用了安装目录以外的文件，安装程序会停止，保留原方案。请先将该方案另存为其他名称，腾出 **Inkpoint** 名称后再试。恢复时如发现备份记录不完整，程序会在更改指针设置前停止。此时可到“鼠标属性 → 指针”中手动选择之前的方案。

如果 Windows 阻止未签名脚本，可在“鼠标属性 → 指针 → 浏览”中手动选择 `cursors` 文件夹内的文件，另存为新方案。如果系统刷新后“人员选择”单独恢复了默认图标，可再次运行安装程序刷新。

## 可选的网页指针

[Windows 的鼠标设置](https://learn.microsoft.com/en-us/windows/win32/menurc/about-cursors)负责标准系统指针。[Chromium 会自行绘制部分指针](https://chromium.googlesource.com/chromium/src/+/main/ui/base/win/win_cursor_factory.cc)。扩展在你选定的网页中替换下表对应的 CSS 指针。

1. 将发布页中包含 **Browser** 的 ZIP 解压到长期保留的位置，或直接使用 Windows 包中的 `extension` 文件夹。
2. 在 [Edge](https://learn.microsoft.com/zh-cn/microsoft-edge/extensions/getting-started/extension-sideloading) 或 [Chrome](https://developer.chrome.com/docs/extensions/get-started/tutorial/hello-world#load-unpacked) 的扩展管理页启用开发者模式，选择“加载已解压的扩展程序”，选中包含 `manifest.json` 的文件夹。
3. 在普通网页上点击扩展菜单里的 **Inkpoint Cursors**。出现 **ON** 后，将鼠标移到目标上。再次点击或重新加载页面即可恢复。

| 操作 | CSS 指针名称 |
| --- | --- |
| 调整列宽、行高 | `col-resize`、`row-resize` |
| 放大、缩小图片 | `zoom-in`、`zoom-out` |
| 抓取、拖动 | `grab`、`grabbing` |
| 选择单元格、竖排文本 | `cell`、`vertical-text` |
| 复制、快捷方式、上下文菜单 | `copy`、`alias`、`context-menu` |

扩展使用 `activeTab` 和 `scripting` 临时检查当前页主文档中指针的样式，不申请长期访问所有站点，也不会通过网络发送数据。出现 **!** 表示当前页阻止了扩展。浏览器自身界面、受限页面、内嵌框架和桌面应用不在扩展的作用范围内。网站自行指定的光标图片和画布绘制的指针会保留。网页策略或高优先级样式也可能阻止替换。

`extras` 中另有这 11 个独立 CUR 文件，适合支持自定义指针的应用。如果将它们指定为 Windows 的标准角色，所有使用该角色的位置都会一起改变。

## 生成和验证

发布包可以直接使用。若要重新生成资源，请在安装了 .NET Framework 4.8 和 WPF 的 64 位 Windows 上，从仓库根目录运行以下 PowerShell 命令。Python 验证脚本只需要标准库。安装测试在内存中检查备份记录和方案路径，不更改 Windows 设置。

```powershell
.\build.ps1
python tests/check.py
.\tests\installer.ps1
```

[生成程序](src)会将每个尺寸独立放大三倍绘制，再结合透明度缩小以平滑边缘。静态指针包含 32、40、48、56、64、72、80、96、112、128 像素十档。“后台运行”和“忙”各有 24 帧，提供六档尺寸，最大 96 像素。用 Chrome 或 Edge 打开 `tests/web.html` 可运行网页测试。生成和测试均不会应用系统方案。

[反馈问题](https://github.com/Zou52Ni/inkpoint-cursors/issues)时，请注明指针名称、屏幕缩放比例、浏览器或应用版本和复现步骤。截图请遮挡个人信息。

Inkpoint 是独立项目。圆角箭头参考了 OpenAI 电脑操作演示中的指针，紧凑手形参考了 Jepri Creations 的 Windows 11 Cursors Light HD v2。包内图形均由本项目的路径绘制。
