using Godot;
using System;

namespace Game.Core
{
	public partial class Logger
	{
		public static void Log(LogLevel level, params Object[] message)
		{
			var dateTime = DateTime.Now;
			string timeStamp = $"[{dateTime:yyyy-MM-dd HH:mm:ss}]";
			var callingMethod = new System.Diagnostics.StackTrace().GetFrame(2).GetMethod();
			string logMessage = $"{timeStamp} [{level}] [{callingMethod.DeclaringType.Name}] [{callingMethod.Name}]";

			string logColor = "CYAN";
			switch (level)
			{
				case LogLevel.DEBUG:
					logColor = "WHITE";
					break;
				case LogLevel.INFO:
					logColor = "CYAN";
					break;
				case LogLevel.WARNING:
					logColor = "YELLOW";
					break;
				case LogLevel.ERROR:
					logColor = "MAROON";
					break;
				default:
					break;
			}

			GD.PrintRich([$"[color={logColor}]{logMessage}[/color]", .. message]);

		}
		public static void Debug(params Object[] message)
		{
			Log(LogLevel.DEBUG, message);
		}
		public static void Info(params Object[] message)
		{
			Log(LogLevel.INFO, message);
		}
		public static void Warning(params Object[] message)
		{
			Log(LogLevel.WARNING, message);
		}
		public static void Error(params Object[] message)
		{
			Log(LogLevel.ERROR, message);
		}
	}
}
