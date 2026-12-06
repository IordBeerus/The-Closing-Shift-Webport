using System;
using ChillasArtGames.ScriptActivation;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class CB_Customer_Waypoints
{
	[Space]
	public Transform waypoint;

	[Space]
	public bool extra;

	public bool halt;

	public float stopTime;

	public Transform faceObj;

	public Transform teleportTo;

	public bool warpAgent;

	public bool parentObj;

	public bool deparentObj;

	public bool activateOnLoad;

	public bool activated;

	public UnityEvent reachEvent;

	public bool changeDiaType;

	public ActivationType diaTypeChange;
}
