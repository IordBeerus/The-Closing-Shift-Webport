using UnityEngine;

public class Rotator : MonoBehaviour
{
	public enum axis
	{
		X = 0,
		Y = 1,
		Z = 2
	}

	public axis rotateAxis;

	public float rotateSpeed;

	public bool inverse;

	private void Update()
	{
		if (rotateAxis == axis.X)
		{
			if (!inverse)
			{
				base.transform.Rotate(rotateSpeed * Time.deltaTime, 0f, 0f);
			}
			else
			{
				base.transform.Rotate((0f - rotateSpeed) * Time.deltaTime, 0f, 0f);
			}
		}
		else if (rotateAxis == axis.Y)
		{
			if (!inverse)
			{
				base.transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f);
			}
			else
			{
				base.transform.Rotate(0f, (0f - rotateSpeed) * Time.deltaTime, 0f);
			}
		}
		else if (rotateAxis == axis.Z)
		{
			if (!inverse)
			{
				base.transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
			}
			else
			{
				base.transform.Rotate(0f, 0f, (0f - rotateSpeed) * Time.deltaTime);
			}
		}
	}
}
