using System;
using System.Text;

namespace TiffCropper
{
    /// <summary>
    /// 操作日志记录器
    /// </summary>
    public class Logger
    {
        private readonly StringBuilder _logBuilder;
        private static Logger _instance;

        /// <summary>
        /// 获取单例实例
        /// </summary>
        public static Logger Instance => _instance ?? (_instance = new Logger());

        private Logger()
        {
            _logBuilder = new StringBuilder();
        }

        /// <summary>
        /// 记录操作日志
        /// </summary>
        /// <param name="operationType">操作类型</param>
        /// <param name="target">操作对象</param>
        /// <param name="success">是否成功</param>
        /// <param name="errorMessage">错误信息（可选）</param>
        public void Log(string operationType, string target, bool success, string errorMessage = null)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var result = success ? "成功" : "失败";
            var logEntry = $"[{timestamp}] {operationType} | 对象: {target} | 结果: {result}";

            if (!success && !string.IsNullOrEmpty(errorMessage))
            {
                logEntry += $" | 错误: {errorMessage}";
            }

            _logBuilder.AppendLine(logEntry);
            OnLogAdded?.Invoke(this, logEntry);
        }

        /// <summary>
        /// 日志添加事件
        /// </summary>
        public event EventHandler<string> OnLogAdded;

        /// <summary>
        /// 获取所有日志内容
        /// </summary>
        public string GetAllLogs()
        {
            return _logBuilder.ToString();
        }

        /// <summary>
        /// 清空日志
        /// </summary>
        public void Clear()
        {
            _logBuilder.Clear();
        }
    }
}
