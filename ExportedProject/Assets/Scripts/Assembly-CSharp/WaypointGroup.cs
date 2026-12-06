using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class WaypointGroup : MonoBehaviour
{
	public List<Transform> Waypoints = new List<Transform>();

	private void Update()
	{
		if (base.transform.childCount < Waypoints.Count)
		{
			Waypoints.Clear();
		}
		if (base.transform.childCount <= Waypoints.Count)
		{
			return;
		}
		foreach (Transform item in base.transform)
		{
			Waypoints.Add(item);
		}
	}

	private void OnDrawGizmos()
	{
		if (Waypoints.Count <= 0)
		{
			return;
		}
		Gizmos.color = new Color(1f, 0.92f, 0.016f, 0.5f);
		foreach (Transform waypoint in Waypoints)
		{
			Gizmos.DrawSphere(waypoint.position, 0.5f);
		}
	}
}
