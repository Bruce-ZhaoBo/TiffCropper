# TiffCropper - TIFF 图像截取工具

基于 .NET Framework 4.8 的 WinForms 桌面应用程序，用于从单个或一批 TIFF 文件的图层（帧）中按固定矩形区域截取图像，并将结果保存为 BMP。

## 功能特性

### 核心功能：单文件截取
- **基础截取**：手动调整截取区域的位置（X/Y 坐标）和尺寸（宽/高），截取 TIFF 图像指定区域
- **多图层处理**：
  - 自动识别 TIFF 文件中的所有图层（帧）
  - 对所有图层应用同一套截取参数
  - 截取后的子图保存格式为 BMP
- **命名规则**：`原文件名_图层索引.bmp`（例：`test.tiff` 的第 0 层保存为 `test_0.bmp`）

### 扩展功能：批量处理
- **参数复用**：将单文件设定的截取参数应用到整个文件夹
- **批量确认**：执行前弹出确认弹窗，提示文件数量
- **自动归类**：同一图层的截取结果自动归类到同一文件夹（如 `图层 0`、`图层 1`）
- **自定义保存路径**：支持指定批量处理结果的根目录

### 辅助功能
- **操作日志**：实时记录所有操作，包含时间、类型、对象、结果
- **首次使用引导**：启动时显示简易使用指南
- **悬停提示**：关键参数输入框提供说明

## 运行要求

- Windows 操作系统
- .NET Framework 4.8 运行时

## 开发和编译

需要 Windows 开发环境，以及 Visual Studio 或 Build Tools 中的 .NET Framework 4.8 Developer Pack/Targeting Pack。

使用 Visual Studio 打开 `TiffCropper.csproj` 编译，或使用命令行：

```bash
msbuild TiffCropper.csproj /p:Configuration=Release
```

项目使用 SDK-style `.csproj`，目标框架为 `net48`，启用 WinForms：

```xml
<TargetFramework>net48</TargetFramework>
<UseWindowsForms>true</UseWindowsForms>
```

## 使用流程

### 单文件截取

1. 点击“浏览...”选择 `.tif` 或 `.tiff` 文件。
2. 程序读取图层数和首帧图像尺寸，并在未手动设置保存路径时默认输出到源文件所在目录。
3. 设置截取矩形：
   - `X`、`Y` 为左上角像素坐标。
   - `宽度`、`高度` 为截取区域尺寸。
   - 截取区域必须完全位于当前图层范围内，否则该图层会失败并记录日志。
4. 保持“处理所有图层”勾选后点击“开始截取”。
5. 输出文件按 `原文件名_图层索引.bmp` 保存。

### 批量截取

1. 点击“浏览...”选择包含 TIFF 文件的文件夹。
2. 程序只扫描该文件夹第一层目录中的 `.tif` 和 `.tiff` 文件，不递归子目录。
3. 设置批量保存根目录；默认值为源文件夹下的 `截取结果`。
4. 点击“批量截取”并确认文件数量。
5. 程序按图层索引创建输出目录，例如：

```text
截取结果/
  图层 0/
    sample_0.bmp
  图层 1/
    sample_1.bmp
```

## 行为约束和常见问题

- **图层选择**：当前界面未提供指定单个图层的输入框。取消勾选“处理所有图层”后不会自动选择图层，建议保持默认勾选。
- **截取边界**：`X + 宽度` 不能超过图层宽度，`Y + 高度` 不能超过图层高度。超出范围时会记录“截取区域超出图像边界”。
- **输入格式**：文件选择器和批量扫描面向 `.tif`、`.tiff` 文件；实际解码依赖 `System.Drawing.Image.FromFile` 对该 TIFF 的支持。
- **批量范围**：批量处理不会递归子文件夹。
- **输出格式**：所有截取结果固定保存为 BMP。
- **构建失败**：如果提示缺少 `net48` reference assemblies，请安装 .NET Framework 4.8 Developer Pack/Targeting Pack 后重新执行 `msbuild`。

## 界面规格

- 精简中文界面
- 可调整窗口大小，最小尺寸约 900 x 550
- 启动时显示简易使用指南

## 项目结构

| 文件 | 说明 |
|-----|------|
| Program.cs | 程序入口 |
| MainForm.cs | 主窗体界面 |
| TiffProcessor.cs | Tiff 图像处理核心类 |
| BatchProcessor.cs | 批量处理逻辑 |
| CropParameters.cs | 截取参数模型 |
| Logger.cs | 日志记录器 |

## License

MIT License
