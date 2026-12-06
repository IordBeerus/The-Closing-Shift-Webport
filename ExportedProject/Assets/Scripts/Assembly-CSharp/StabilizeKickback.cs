using UnityEngine;

public class StabilizeKickback : MonoBehaviour
{
	public float returnSpeed = 2f;

	public Transform myTransform;

	private void LateUpdate()
	{
		myTransform.localRotation = Quaternion.Slerp(myTransform.localRotation, Quaternion.identity, Time.deltaTime * returnSpeed);
	}
}
