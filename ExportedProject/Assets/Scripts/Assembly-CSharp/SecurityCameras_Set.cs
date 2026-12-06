using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class SecurityCameras_Set
{
	public Transform camPos;

	public Transform LookAtPt;

	public UnityEvent onSwitch;
}
