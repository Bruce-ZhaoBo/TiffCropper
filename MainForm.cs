using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Threading.Tasks;

namespace TiffCropper
{
    public partial class MainForm : Form
    {
        private readonly TiffProcessor _tiffProcessor = new TiffProcessor();
        private readonly BatchProcessor _batchProcessor = new BatchProcessor();
        private readonly Logger _logger = Logger.Instance;

        private string _currentTiffPath;
        private int _totalFrames;
        private Size _imageSize;

        // 控件
        private GroupBox grpSingleFile;
        private GroupBox grpBatch;
        private GroupBox grpLog;
        private GroupBox grpParameters;

        private TextBox txtFilePath;
        private Button btnBrowseFile;
        private Label lblFrameCount;
        private Label lblImageSize;

        private NumericUpDown numX;
        private NumericUpDown numY;
        private NumericUpDown numWidth;
        private NumericUpDown numHeight;
        private Button btnCropSingle;
        private TextBox txtOutputPath;
        private Button btnBrowseOutput;

        private TextBox txtFolderPath;
        private Button btnBrowseFolder;
        private Label lblFileCount;
        private TextBox txtBatchOutputPath;
        private Button btnBrowseBatchOutput;
        private Button btnBatchProcess;

        private TextBox txtLog;
        private ProgressBar progressBar;

        private CheckBox chkAllFrames;

        public MainForm()
        {
            InitializeComponent();
            _logger.OnLogAdded += Logger_OnLogAdded;
        }

        private void InitializeComponent()
        {
            // 窗体设置
            this.Text = "Tiff 图像截取工具";
            this.Size = new Size(1000, 650);
            this.MinimumSize = new Size(900, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.Font = new Font("微软雅黑", 9F);

            // ==================== 参数设置区域 ====================
            grpParameters = new GroupBox
            {
                Text = "截取参数",
                Location = new Point(12, 12),
                Size = new Size(300, 120)
            };

            var lblX = new Label { Text = "X 坐标:", Location = new Point(15, 25), AutoSize = true };
            numX = new NumericUpDown { Location = new Point(80, 22), Width = 80, Maximum = 100000 };
            var tipX = new ToolTip();
            tipX.SetToolTip(numX, "截取区域的起始 X 坐标");

            var lblY = new Label { Text = "Y 坐标:", Location = new Point(170, 25), AutoSize = true };
            numY = new NumericUpDown { Location = new Point(235, 22), Width = 80, Maximum = 100000 };

            var lblWidth = new Label { Text = "宽度:", Location = new Point(15, 60), AutoSize = true };
            numWidth = new NumericUpDown { Location = new Point(80, 57), Width = 80, Maximum = 100000, Value = 100 };

            var lblHeight = new Label { Text = "高度:", Location = new Point(170, 60), AutoSize = true };
            numHeight = new NumericUpDown { Location = new Point(235, 57), Width = 80, Maximum = 100000, Value = 100 };

            chkAllFrames = new CheckBox
            {
                Text = "处理所有图层",
                Location = new Point(15, 90),
                Checked = true,
                AutoSize = true
            };

            grpParameters.Controls.AddRange(new Control[] {
                lblX, numX, lblY, numY,
                lblWidth, numWidth, lblHeight, numHeight,
                chkAllFrames
            });

            // ==================== 单文件处理区域 ====================
            grpSingleFile = new GroupBox
            {
                Text = "单文件截取",
                Location = new Point(12, 140),
                Size = new Size(470, 180)
            };

            var lblFile = new Label { Text = "文件路径:", Location = new Point(15, 25), AutoSize = true };
            txtFilePath = new TextBox { Location = new Point(80, 22), Width = 280, ReadOnly = true };
            btnBrowseFile = new Button { Text = "浏览...", Location = new Point(370, 20), Width = 80 };
            btnBrowseFile.Click += BtnBrowseFile_Click;

            lblFrameCount = new Label { Text = "图层数: -", Location = new Point(15, 55), AutoSize = true };
            lblImageSize = new Label { Text = "图像尺寸: -", Location = new Point(150, 55), AutoSize = true };

            var lblOut = new Label { Text = "保存路径:", Location = new Point(15, 85), AutoSize = true };
            txtOutputPath = new TextBox { Location = new Point(80, 82), Width = 280 };
            btnBrowseOutput = new Button { Text = "浏览...", Location = new Point(370, 80), Width = 80 };
            btnBrowseOutput.Click += BtnBrowseOutput_Click;

            btnCropSingle = new Button
            {
                Text = "开始截取",
                Location = new Point(180, 120),
                Width = 100,
                Height = 35,
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCropSingle.Click += BtnCropSingle_Click;

            grpSingleFile.Controls.AddRange(new Control[] {
                lblFile, txtFilePath, btnBrowseFile,
                lblFrameCount, lblImageSize,
                lblOut, txtOutputPath, btnBrowseOutput,
                btnCropSingle
            });

            // ==================== 批量处理区域 ====================
            grpBatch = new GroupBox
            {
                Text = "批量处理",
                Location = new Point(12, 330),
                Size = new Size(470, 150)
            };

            var lblFolder = new Label { Text = "文件夹:", Location = new Point(15, 25), AutoSize = true };
            txtFolderPath = new TextBox { Location = new Point(80, 22), Width = 280, ReadOnly = true };
            btnBrowseFolder = new Button { Text = "浏览...", Location = new Point(370, 20), Width = 80 };
            btnBrowseFolder.Click += BtnBrowseFolder_Click;

            lblFileCount = new Label { Text = "文件数: -", Location = new Point(15, 55), AutoSize = true };

            var lblBatchOut = new Label { Text = "保存路径:", Location = new Point(15, 85), AutoSize = true };
            txtBatchOutputPath = new TextBox { Location = new Point(80, 82), Width = 280 };
            btnBrowseBatchOutput = new Button { Text = "浏览...", Location = new Point(370, 80), Width = 80 };
            btnBrowseBatchOutput.Click += BtnBrowseBatchOutput_Click;

            btnBatchProcess = new Button
            {
                Text = "批量截取",
                Location = new Point(180, 115),
                Width = 100,
                Height = 30,
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBatchProcess.Click += BtnBatchProcess_Click;

            grpBatch.Controls.AddRange(new Control[] {
                lblFolder, txtFolderPath, btnBrowseFolder,
                lblFileCount,
                lblBatchOut, txtBatchOutputPath, btnBrowseBatchOutput,
                btnBatchProcess
            });

            // ==================== 日志区域 ====================
            grpLog = new GroupBox
            {
                Text = "操作日志",
                Location = new Point(495, 12),
                Size = new Size(480, 468)
            };

            txtLog = new TextBox
            {
                Location = new Point(10, 20),
                Size = new Size(460, 400),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Font = new Font("Consolas", 9F)
            };

            var btnClearLog = new Button { Text = "清空日志", Location = new Point(370, 430), Width = 80 };
            btnClearLog.Click += (s, e) => { txtLog.Clear(); _logger.Clear(); };

            grpLog.Controls.AddRange(new Control[] { txtLog, btnClearLog });

            // ==================== 进度条 ====================
            progressBar = new ProgressBar
            {
                Location = new Point(12, 490),
                Width = 470,
                Height = 25,
                Style = ProgressBarStyle.Continuous
            };

            // ==================== 添加到窗体 ====================
            this.Controls.AddRange(new Control[] {
                grpParameters,
                grpSingleFile,
                grpBatch,
                grpLog,
                progressBar
            });

            // 首次使用提示
            ShowStartupTip();
        }

        private void ShowStartupTip()
        {
            var result = MessageBox.Show(
                "欢迎使用 Tiff 图像截取工具！\n\n" +
                "使用步骤：\n" +
                "1. 选择 Tiff 文件或文件夹\n" +
                "2. 设置截取参数（位置和尺寸）\n" +
                "3. 选择保存路径\n" +
                "4. 点击开始截取\n\n" +
                "提示：鼠标悬停在各参数输入框上可查看说明。",
                "使用指南",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void Logger_OnLogAdded(object sender, string logEntry)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action(() => txtLog.AppendText(logEntry + Environment.NewLine)));
            }
            else
            {
                txtLog.AppendText(logEntry + Environment.NewLine);
            }
        }

        private void BtnBrowseFile_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Tiff 文件|*.tif;*.tiff|所有文件|*.*";
                ofd.Title = "选择 Tiff 文件";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LoadTiffFile(ofd.FileName);
                }
            }
        }

        private void LoadTiffFile(string filePath)
        {
            _currentTiffPath = filePath;
            txtFilePath.Text = filePath;

            // 获取图层信息
            _totalFrames = _tiffProcessor.GetFrameCount(filePath);
            _imageSize = _tiffProcessor.GetImageSize(filePath);

            lblFrameCount.Text = $"图层数: {_totalFrames}";
            lblImageSize.Text = $"图像尺寸: {_imageSize.Width} x {_imageSize.Height}";

            // 更新数值控件的最大值
            numX.Maximum = _imageSize.Width;
            numY.Maximum = _imageSize.Height;
            numWidth.Maximum = _imageSize.Width;
            numHeight.Maximum = _imageSize.Height;

            // 默认保存路径
            if (string.IsNullOrEmpty(txtOutputPath.Text))
            {
                txtOutputPath.Text = Path.GetDirectoryName(filePath);
            }

            _logger.Log("打开文件", filePath, true);
        }

        private void BtnBrowseOutput_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "选择保存路径";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtOutputPath.Text = fbd.SelectedPath;
                }
            }
        }

        private void BtnCropSingle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentTiffPath))
            {
                MessageBox.Show("请先选择 Tiff 文件", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtOutputPath.Text))
            {
                MessageBox.Show("请选择保存路径", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var parameters = new CropParameters
            {
                X = (int)numX.Value,
                Y = (int)numY.Value,
                Width = (int)numWidth.Value,
                Height = (int)numHeight.Value,
                ProcessAllFrames = chkAllFrames.Checked
            };

            try
            {
                var result = _tiffProcessor.CropSingleFile(_currentTiffPath, txtOutputPath.Text, parameters);
                MessageBox.Show($"截取完成！成功截取 {result.Length} 个图层", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"截取失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBrowseFolder_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "选择包含 Tiff 文件的文件夹";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtFolderPath.Text = fbd.SelectedPath;
                    var files = _batchProcessor.GetTiffFiles(fbd.SelectedPath);
                    lblFileCount.Text = $"文件数: {files.Length}";

                    // 默认批量保存路径
                    if (string.IsNullOrEmpty(txtBatchOutputPath.Text))
                    {
                        txtBatchOutputPath.Text = Path.Combine(fbd.SelectedPath, "截取结果");
                    }
                }
            }
        }

        private void BtnBrowseBatchOutput_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "选择批量保存根目录";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtBatchOutputPath.Text = fbd.SelectedPath;
                }
            }
        }

        private void BtnBatchProcess_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFolderPath.Text))
            {
                MessageBox.Show("请先选择文件夹", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtBatchOutputPath.Text))
            {
                MessageBox.Show("请选择保存路径", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var files = _batchProcessor.GetTiffFiles(txtFolderPath.Text);
            if (files.Length == 0)
            {
                MessageBox.Show("未找到 Tiff 文件", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 确认弹窗
            var confirm = MessageBox.Show(
                $"即将对 {files.Length} 个 Tiff 文件执行批量截取，是否确认？",
                "确认批量操作",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            var parameters = new CropParameters
            {
                X = (int)numX.Value,
                Y = (int)numY.Value,
                Width = (int)numWidth.Value,
                Height = (int)numHeight.Value,
                ProcessAllFrames = chkAllFrames.Checked
            };

            progressBar.Maximum = files.Length;
            progressBar.Value = 0;

            // 异步执行批量处理
            Task.Run(() =>
            {
                var result = _batchProcessor.ProcessBatch(
                    txtFolderPath.Text,
                    txtBatchOutputPath.Text,
                    parameters,
                    (current, total, file) =>
                    {
                        this.Invoke(new Action(() =>
                        {
                            progressBar.Value = current;
                        }));
                    }
                );

                this.Invoke(new Action(() =>
                {
                    progressBar.Value = progressBar.Maximum;
                    MessageBox.Show(
                        $"批量截取完成！\n成功: {result.SuccessCount}\n失败: {result.FailedCount}",
                        "完成",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }));
            });
        }
    }
}
