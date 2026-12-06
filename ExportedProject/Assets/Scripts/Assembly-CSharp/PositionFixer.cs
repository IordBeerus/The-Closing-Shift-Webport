using UnityEngine;

public class PositionFixer : MonoBehaviour
{
	public Transform target;

	private void Update()
	{
		base.transform.position = target.position;
	}
}
