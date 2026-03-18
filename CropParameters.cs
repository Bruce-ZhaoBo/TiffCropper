namespace TiffCropper
{
    /// <summary>
    /// 截取参数模型
    /// </summary>
    public class CropParameters
    {
        /// <summary>
        /// 截取区域 X 坐标
        /// </summary>
        public int X { get; set; }

        /// <summary>
        /// 截取区域 Y 坐标
        /// </summary>
        public int Y { get; set; }

        /// <summary>
        /// 截取区域宽度
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// 截取区域高度
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        /// 是否处理所有图层
        /// </summary>
        public bool ProcessAllFrames { get; set; } = true;

        /// <summary>
        /// 指定处理的图层索引列表（当 ProcessAllFrames 为 false 时使用）
        /// </summary>
        public int[] SpecificFrameIndices { get; set; }

        /// <summary>
        /// 创建副本
        /// </summary>
        public CropParameters Clone()
        {
            return new CropParameters
            {
                X = this.X,
                Y = this.Y,
                Width = this.Width,
                Height = this.Height,
                ProcessAllFrames = this.ProcessAllFrames,
                SpecificFrameIndices = this.SpecificFrameIndices
            };
        }
    }
}
