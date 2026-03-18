using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace TiffCropper
{
    /// <summary>
    /// Tiff 图像处理核心类
    /// </summary>
    public class TiffProcessor
    {
        private readonly Logger _logger = Logger.Instance;

        /// <summary>
        /// 获取 Tiff 文件的图层数量
        /// </summary>
        /// <param name="filePath">Tiff 文件路径</param>
        /// <returns>图层数量</returns>
        public int GetFrameCount(string filePath)
        {
            try
            {
                using (var image = Image.FromFile(filePath))
                {
                    var frameCount = image.GetFrameCount(FrameDimension.Page);
                    _logger.Log("获取图层数量", filePath, true);
                    return frameCount;
                }
            }
            catch (Exception ex)
            {
                _logger.Log("获取图层数量", filePath, false, ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// 获取 Tiff 图像尺寸
        /// </summary>
        /// <param name="filePath">Tiff 文件路径</param>
        /// <returns>图像尺寸</returns>
        public Size GetImageSize(string filePath)
        {
            try
            {
                using (var image = Image.FromFile(filePath))
                {
                    return image.Size;
                }
            }
            catch (Exception ex)
            {
                _logger.Log("获取图像尺寸", filePath, false, ex.Message);
                return Size.Empty;
            }
        }

        /// <summary>
        /// 获取指定图层尺寸
        /// </summary>
        /// <param name="filePath">Tiff 文件路径</param>
        /// <param name="frameIndex">图层索引</param>
        /// <returns>图像尺寸</returns>
        public Size GetFrameSize(string filePath, int frameIndex)
        {
            try
            {
                using (var image = Image.FromFile(filePath))
                {
                    image.SelectActiveFrame(FrameDimension.Page, frameIndex);
                    return image.Size;
                }
            }
            catch (Exception ex)
            {
                _logger.Log($"获取图层{frameIndex}尺寸", filePath, false, ex.Message);
                return Size.Empty;
            }
        }

        /// <summary>
        /// 截取单个 Tiff 文件的指定图层
        /// </summary>
        /// <param name="sourcePath">源 Tiff 文件路径</param>
        /// <param name="outputDirectory">输出目录</param>
        /// <param name="parameters">截取参数</param>
        /// <returns>成功截取的图层列表</returns>
        public int[] CropSingleFile(string sourcePath, string outputDirectory, CropParameters parameters)
        {
            _logger.Log("开始截取", sourcePath, true);

            var fileName = Path.GetFileNameWithoutExtension(sourcePath);
            var frameIndices = parameters.ProcessAllFrames
                ? GetAllFrameIndices(sourcePath)
                : parameters.SpecificFrameIndices ?? new int[0];

            var successFrames = new System.Collections.Generic.List<int>();

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            foreach (var frameIndex in frameIndices)
            {
                try
                {
                    var outputPath = Path.Combine(outputDirectory, $"{fileName}_{frameIndex}.bmp");
                    CropFrame(sourcePath, outputPath, frameIndex, parameters);
                    successFrames.Add(frameIndex);
                    _logger.Log($"截取图层{frameIndex}", sourcePath, true);
                }
                catch (Exception ex)
                {
                    _logger.Log($"截取图层{frameIndex}", sourcePath, false, ex.Message);
                }
            }

            return successFrames.ToArray();
        }

        /// <summary>
        /// 截取指定图层并保存为 BMP
        /// </summary>
        private void CropFrame(string sourcePath, string outputPath, int frameIndex, CropParameters parameters)
        {
            using (var sourceImage = Image.FromFile(sourcePath))
            {
                sourceImage.SelectActiveFrame(FrameDimension.Page, frameIndex);

                // 验证截取参数
                var cropRect = new Rectangle(parameters.X, parameters.Y, parameters.Width, parameters.Height);
                if (cropRect.X < 0 || cropRect.Y < 0 ||
                    cropRect.Right > sourceImage.Width ||
                    cropRect.Bottom > sourceImage.Height)
                {
                    throw new ArgumentException("截取区域超出图像边界");
                }

                using (var croppedImage = new Bitmap(parameters.Width, parameters.Height))
                using (var g = Graphics.FromImage(croppedImage))
                {
                    g.DrawImage(sourceImage, new Rectangle(0, 0, parameters.Width, parameters.Height), cropRect, GraphicsUnit.Pixel);
                    croppedImage.Save(outputPath, ImageFormat.Bmp);
                }
            }
        }

        /// <summary>
        /// 获取所有图层索引
        /// </summary>
        private int[] GetAllFrameIndices(string filePath)
        {
            var frameCount = GetFrameCount(filePath);
            var indices = new int[frameCount];
            for (int i = 0; i < frameCount; i++)
            {
                indices[i] = i;
            }
            return indices;
        }
    }
}
