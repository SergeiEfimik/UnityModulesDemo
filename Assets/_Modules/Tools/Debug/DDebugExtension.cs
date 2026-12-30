using System;
using System.Diagnostics;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Modules.Tools.Debug
{
    public static class DDebugExtension
    {
        [HideInCallstack, Conditional(DDebug.LogsEnabled)]
        public static void Log(this object source, object message, Object context = null) =>
            DDebug.Log(source, message, context);

        [HideInCallstack, Conditional(DDebug.LogsEnabled)]
        public static void LogWarning(this object source, object message, Object context = null) =>
            DDebug.Warning(source, message, context);

        [HideInCallstack, Conditional(DDebug.LogsEnabled)]
        public static void LogError(this object source, object message, Object context = null) =>
            DDebug.Error(source, message, context);

        [HideInCallstack, Conditional(DDebug.LogsEnabled)]
        public static void LogException(this object source, Exception exception, Object context = null) =>
            DDebug.Exception(source, exception, context);
    }
}