using UnityEngine;

public class RotateObject : MonoBehaviour
{
	public float rotateSpd = 0.2f;

	public Space rotSpace;

	public bool rotate = true;

	private void FixedUpdate()
	{
		if (rotate)
		{
			if (rotSpace == Space.Self)
			{
				base.transform.Rotate(0f, rotateSpd, 0f, Space.Self);
			}
			if (rotSpace == Space.World)
			{
				base.transform.Rotate(0f, rotateSpd, 0f, Space.World);
			}
		}
	}

	public void StopRotate()
	{
		rotate = false;
	}

	public void StartRotate()
	{
		rotate = true;
	}
}
