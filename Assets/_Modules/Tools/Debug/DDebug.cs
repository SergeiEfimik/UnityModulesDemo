using System;
using System.Diagnostics;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Modules.Tools.Debug
{
    [AutoStaticsCleanup]
    public static partial class DDebug
    {
        public const string LogsEnabled = "LOGS_ENABLED";

        private const int MessageSizeLimit
#if UNITY_EDITOR
            = 1024 * 15;
#else
            = 900;
#endif
        private static int _messagesCount;
        private static string _staticPrefix = string.Empty;
        private static Func<string> _dynamicPrefix;

        [OnCodeInitializing]
        private static void Initialize()
        {
#if LOGS_ENABLED
            UnityEngine.Debug.unityLogger.logEnabled = true;
            UnityEngine.Debug.unityLogger.filterLogType = LogType.Log;
            Log(nameof(DDebug), $"Logger enabled. Filter type: {UnityEngine.Debug.unityLogger.filterLogType}");
#else
            UnityEngine.Debug.unityLogger.logEnabled = false;
            UnityEngine.Debug.unityLogger.filterLogType = LogType.Exception;
#endif
        }

        [Conditional(LogsEnabled)]
        public static void SetPrefix(string staticPrefix)
        {
            _staticPrefix = staticPrefix;
            _dynamicPrefix = null;
        }

        [Conditional(LogsEnabled)]
        public static void SetPrefix(Func<string> dynamicPrefix) => _dynamicPrefix = dynamicPrefix;

        [Conditional(LogsEnabled)]
        public static void ResetMessagesCount() => _messagesCount = 0;

        [HideInCallstack, Conditional(LogsEnabled)]
        public static void Log(object source, object message, Object context = null) =>
            LogMessage(source, message, UnityEngine.Debug.Log, context);

        [HideInCallstack, Conditional(LogsEnabled)]
        public static void Warning(object source, object message, Object context = null) =>
            LogMessage(source, message, UnityEngine.Debug.LogWarning, context);

        [HideInCallstack, Conditional(LogsEnabled)]
        public static void Error(object source, object message, Object context = null) =>
            LogMessage(source, message, UnityEngine.Debug.LogError, context);

        [HideInCallstack, Conditional(LogsEnabled)]
        public static void Exception(object source, Exception exception, Object context = null)
        {
            Error(source, exception.Message, context);
            UnityEngine.Debug.LogException(exception, context);
        }

        [HideInCallstack, Conditional(LogsEnabled)]
        private static void LogMessage(object source, object message, Action<string, Object> logAction, Object context)
        {
            var sourceType = source.GetType();
            string sourceName = sourceType == typeof(string) ? source.ToString() : sourceType.Name;

            _messagesCount++;
            string prefix = _dynamicPrefix != null ? _dynamicPrefix() : _staticPrefix;
            string messageText = new StringBuilder("(")
                .Append(_messagesCount)
                .Append(") ")
                .Append(prefix)
                .Append('[')
                .Append(sourceName)
                .Append("]: ")
                .Append(message)
                .ToString();

            while (true)
            {
                if (messageText.Length > MessageSizeLimit)
                {
                    string logMessage = messageText[..MessageSizeLimit];
                    logAction.Invoke(logMessage, context);
                    messageText = new StringBuilder("<continuation of previous message>\n")
                        .Append(messageText, MessageSizeLimit, messageText.Length - MessageSizeLimit)
                        .ToString();
                    continue;
                }

                logAction.Invoke(messageText, context);
                break;
            }
        }
    }
}