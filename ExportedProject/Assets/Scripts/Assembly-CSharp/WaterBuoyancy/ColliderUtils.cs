using UnityEngine;

namespace WaterBuoyancy
{
	public static class ColliderUtils
	{
		public static bool IsPointInsideCollider(Vector3 point, Collider collider, ref Bounds colliderBounds)
		{
			float magnitude = colliderBounds.size.magnitude;
			if (Physics.Raycast(new Ray(point, collider.transform.position - point), out var hitInfo, magnitude) && hitInfo.collider == collider)
			{
				return false;
			}
			return true;
		}
	}
}
