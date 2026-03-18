# TiffCropper - Tiff 图像截取工具

一个简单实用的 Tiff 多图层图像截取工具，支持单文件和批量处理。

## 功能特性

- **单文件截取**：选择单个 Tiff 文件，截取指定区域
- **批量处理**：批量处理整个文件夹中的 Tiff 文件
- **多图层支持**：自动识别 Tiff 文件中的所有图层，可选择处理全部或指定图层
- **自定义截取区域**：设置 X、Y 坐标和宽度、高度
- **操作日志**：实时记录所有操作状态

## 使用方法

1. 选择 Tiff 文件或包含 Tiff 文件的文件夹
2. 设置截取参数（起始坐标和截取尺寸）
3. 选择保存路径
4. 点击开始截取

## 运行要求

- Windows 操作系统
- .NET Framework 4.5+

## 编译

使用 Visual Studio 打开 `TiffCropper.csproj` 编译，或使用命令行：

```bash
msbuild TiffCropper.csproj
```

## 输出格式

截取的图层保存为 BMP 格式，命名规则：`原文件名_图层索引.bmp`

## License

MIT License
