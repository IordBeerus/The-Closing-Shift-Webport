using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class ObjectsToFace
{
	public Transform obj;

	public bool notBasedOnTimer;

	public float lookSpd = 2f;

	public float lookDur = 2f;

	public UnityEvent onReach;
}
