using Godot;
using System;

namespace Game.Core
{
    public partial class Logger
    {
        public static void Log(string level, params Object[] message)
        {
            var dateTime = DateTime.Now;
            string timeStamp = $"[{dateTime:yyyy-MM-dd HH:mm:ss}]";
            var callingMethod = new System.Diagnostics.StackTrace().GetFrame(2).GetMethod();
            string logMessage = $"{timeStamp} [{level}] [{callingMethod.DeclaringType.Name}] [{callingMethod.Name}]";
            GD.Print([logMessage, ..message]);
        }
        public static void Debug(params Object[] message)
        {
            Log("DEBUG", message);
        }
        public static void Info(params Object[] message)
        {
            Log("INFO", message);
        }
        public static void Warning(params Object[] message)
        {
            Log("WARNING", message);
        }
        public static void Error(params Object[] message)
        {
            Log("ERROR", message);
        }
    }
}