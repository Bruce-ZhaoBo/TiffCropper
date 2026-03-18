using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TiffCropper
{
    /// <summary>
    /// 批量处理器
    /// </summary>
    public class BatchProcessor
    {
        private readonly TiffProcessor _tiffProcessor = new TiffProcessor();
        private readonly Logger _logger = Logger.Instance;

        /// <summary>
        /// 获取文件夹内的所有 Tiff 文件
        /// </summary>
        /// <param name="folderPath">文件夹路径</param>
        /// <returns>Tiff 文件路径列表</returns>
        public string[] GetTiffFiles(string folderPath)
        {
            try
            {
                var tiffExtensions = new[] { ".tif", ".tiff" };
                var files = Directory.GetFiles(folderPath, "*.*", SearchOption.TopDirectoryOnly)
                    .Where(f => tiffExtensions.Contains(Path.GetExtension(f).ToLower()))
                    .ToArray();

                _logger.Log("扫描文件夹", folderPath, true);
                return files;
            }
            catch (Exception ex)
            {
                _logger.Log("扫描文件夹", folderPath, false, ex.Message);
                return new string[0];
            }
        }

        /// <summary>
        /// 批量截取
        /// </summary>
        /// <param name="folderPath">源文件夹路径</param>
        /// <param name="outputRootDirectory">输出根目录</param>
        /// <param name="parameters">截取参数</param>
        /// <param name="progressCallback">进度回调</param>
        /// <returns>处理结果统计</returns>
        public BatchResult ProcessBatch(string folderPath, string outputRootDirectory, CropParameters parameters, Action<int, int, string> progressCallback = null)
        {
            _logger.Log("开始批量截取", folderPath, true);

            var result = new BatchResult();
            var tiffFiles = GetTiffFiles(folderPath);

            if (tiffFiles.Length == 0)
            {
                _logger.Log("批量截取完成", folderPath, true, "未找到 Tiff 文件");
                return result;
            }

            // 确定需要处理的图层
            var frameIndices = parameters.ProcessAllFrames
                ? GetMaxFrameCount(tiffFiles)
                : parameters.SpecificFrameIndices ?? new int[0];

            // 创建按图层分类的输出目录
            var frameDirectories = CreateFrameDirectories(outputRootDirectory, frameIndices);

            // 处理每个文件
            int processedCount = 0;
            foreach (var tiffFile in tiffFiles)
            {
                try
                {
                    var fileName = Path.GetFileNameWithoutExtension(tiffFile);
                    foreach (var frameIndex in frameIndices)
                    {
                        try
                        {
                            var outputDir = frameDirectories.ContainsKey(frameIndex)
                                ? frameDirectories[frameIndex]
                                : outputRootDirectory;

                            var outputPath = Path.Combine(outputDir, $"{fileName}_{frameIndex}.bmp");

                            // 单独处理每个图层
                            var singleParams = new CropParameters
                            {
                                X = parameters.X,
                                Y = parameters.Y,
                                Width = parameters.Width,
                                Height = parameters.Height,
                                ProcessAllFrames = false,
                                SpecificFrameIndices = new[] { frameIndex }
                            };

                            _tiffProcessor.CropSingleFile(tiffFile, outputDir, singleParams);
                            result.SuccessCount++;
                        }
                        catch (Exception ex)
                        {
                            result.FailedCount++;
                            _logger.Log($"批量截取图层{frameIndex}", tiffFile, false, ex.Message);
                        }
                    }

                    processedCount++;
                    progressCallback?.Invoke(processedCount, tiffFiles.Length, tiffFile);
                }
                catch (Exception ex)
                {
                    result.FailedCount++;
                    _logger.Log("批量截取文件", tiffFile, false, ex.Message);
                }
            }

            _logger.Log("批量截取完成", folderPath, true, $"成功: {result.SuccessCount}, 失败: {result.FailedCount}");
            return result;
        }

        /// <summary>
        /// 获取所有文件的最大图层数
        /// </summary>
        private int[] GetMaxFrameCount(string[] files)
        {
            var maxFrames = 0;
            foreach (var file in files)
            {
                var count = _tiffProcessor.GetFrameCount(file);
                if (count > maxFrames)
                    maxFrames = count;
            }

            var indices = new int[maxFrames];
            for (int i = 0; i < maxFrames; i++)
                indices[i] = i;

            return indices;
        }

        /// <summary>
        /// 创建按图层分类的目录
        /// </summary>
        private Dictionary<int, string> CreateFrameDirectories(string rootPath, int[] frameIndices)
        {
            var directories = new Dictionary<int, string>();

            if (!Directory.Exists(rootPath))
            {
                Directory.CreateDirectory(rootPath);
            }

            foreach (var index in frameIndices)
            {
                var dirPath = Path.Combine(rootPath, $"图层 {index}");
                if (!Directory.Exists(dirPath))
                {
                    Directory.CreateDirectory(dirPath);
                }
                directories[index] = dirPath;
            }

            return directories;
        }
    }

    /// <summary>
    /// 批量处理结果
    /// </summary>
    public class BatchResult
    {
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public int TotalCount => SuccessCount + FailedCount;
    }
}
