using System;
using UnityEngine;

namespace LunarCatsStudio.SuperCombiner
{
	[Serializable]
	public class GeneralSettings
	{
		public const string DEFAULT_SESSION_NAME = "combinedSession";

		public const string DEFAULT_VERSION_NUMBER = "UNKNOWN";

		private string _version_number = "UNKNOWN";

		private string _session_name = "combinedSession";

		private bool _combine_at_runtime;

		private GameObject _target_game_object;

		public string versionNumber
		{
			get
			{
				return _version_number;
			}
			set
			{
				if (value.Length <= 0)
				{
					value = "UNKNOWN";
				}
				if (value != _version_number)
				{
					_version_number = value;
				}
			}
		}

		public string sessionName
		{
			get
			{
				return _session_name;
			}
			set
			{
				if (value.Length <= 0)
				{
					value = "combinedSession";
				}
				if (value != _session_name)
				{
					_session_name = value;
				}
			}
		}

		public bool combineAtRuntime
		{
			get
			{
				return _combine_at_runtime;
			}
			set
			{
				if (value != _combine_at_runtime)
				{
					_combine_at_runtime = value;
				}
			}
		}

		public GameObject targetGameObject
		{
			get
			{
				return _target_game_object;
			}
			set
			{
				if (value != _target_game_object)
				{
					_target_game_object = value;
				}
			}
		}
	}
}
