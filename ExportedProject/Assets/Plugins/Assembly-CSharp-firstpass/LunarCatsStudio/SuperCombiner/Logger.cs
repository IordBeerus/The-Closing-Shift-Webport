using UnityEngine;

namespace LunarCatsStudio.SuperCombiner
{
	public class Logger
	{
		public enum LogLevel
		{
			LOG_DEBUG = 0,
			LOG_WARNING = 1,
			LOG_ERROR = 2
		}

		private string _logs = " ";

		private static Logger _instance;

		private static bool _display = true;

		public static Logger Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new Logger();
				}
				return _instance;
			}
		}

		public static bool Display
		{
			get
			{
				return _display;
			}
			set
			{
				_display = value;
			}
		}

		public void AddLog(string tag, string log, LogLevel level = LogLevel.LOG_DEBUG, bool display = true)
		{
			string text = " ";
			string text2 = "[" + tag + "] " + log;
			switch (level)
			{
			case LogLevel.LOG_WARNING:
				text = "WARNING: ";
				if (display && _display)
				{
					Debug.LogWarning(text2);
				}
				break;
			case LogLevel.LOG_ERROR:
				text = "ERROR: ";
				if (display && _display)
				{
					Debug.LogError(text2);
				}
				break;
			default:
				text = "DEBUG: ";
				if (display && _display)
				{
					Debug.Log(text2);
				}
				break;
			}
			_logs = _logs + text + text2 + "\n";
		}

		public void ClearLogs()
		{
			_logs = " ";
		}

		public string GetLogs()
		{
			return _logs;
		}
	}
}
