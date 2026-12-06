using System;
using CarWaypointTypeList;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class TCS_CarWaypoints
{
	public Transform wp;

	public CarWaypointType carWaypointType;

	public UnityEvent OnReach;
}
