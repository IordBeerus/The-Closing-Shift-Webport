using UnityEngine;

public class StayUpright : MonoBehaviour
{
	private void FixedUpdate()
	{
		base.transform.eulerAngles = new Vector3(0f, base.transform.eulerAngles.y, 0f);
	}

	private void Update()
	{
		base.transform.eulerAngles = new Vector3(0f, base.transform.eulerAngles.y, 0f);
	}

	private void LateUpdate()
	{
		base.transform.eulerAngles = new Vector3(0f, base.transform.eulerAngles.y, 0f);
	}
}
