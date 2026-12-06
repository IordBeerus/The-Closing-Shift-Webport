using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class Floor
{
	public Transform floorPos;

	public Animator doorAnim;

	public bool opened;

	public UnityEvent OnArrival;
}
