using System;
using UnityEngine;

[Serializable]
public class BCG_EnterExitSettings : ScriptableObject
{
	public const string BCGVersion = "1.0b";

	public static BCG_EnterExitSettings instance;

	public bool enableEnterExit_Photon;

	public KeyCode enterExitVehicleKB = KeyCode.E;

	public bool keepEnginesAlive = true;

	public float enterExitSpeedLimit = 20f;

	public static BCG_EnterExitSettings Instance
	{
		get
		{
			if (instance == null)
			{
				instance = Resources.Load("BCG_EnterExitSettings") as BCG_EnterExitSettings;
			}
			return instance;
		}
	}
}
